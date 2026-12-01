using System.Net.Mail;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioCms.Data;
using PortfolioCms.Infrastructure;
using PortfolioCms.Models;

namespace PortfolioCms.Controllers;

// ─────────────────────────── Employees ───────────────────────────

public class EmployeeListVm
{
    public List<Employee> Employees { get; set; } = [];
    public string Status { get; set; } = "active";
    public string? Q { get; set; }
    public int Active { get; set; }
    public int Left { get; set; }
    public decimal MonthlyPayroll { get; set; }
    public int PendingLeave { get; set; }
    public int OnLeaveToday { get; set; }
    public int MealsToday { get; set; }
    public HashSet<int> OnLeaveIds { get; set; } = [];
}

public class EmployeeProfileVm
{
    public Employee Employee { get; set; } = null!;
    public int LeaveUsed { get; set; }
    public int MealsThisMonth { get; set; }
    public decimal MealRate { get; set; }
    public bool OnLeaveToday { get; set; }
    public List<WorkTask> Tasks { get; set; } = [];
}

/// <summary>Company → Employees: profiles (create / edit / delete) and the profile page that pulls everything together.</summary>
public class EmployeesController(CmsDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? status, string? q)
    {
        status = status is "left" or "all" ? status : "active";
        var today = DateTime.Today;
        var query = db.Employees.AsNoTracking();
        if (status != "all") query = query.Where(e => e.Status == status);
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(e => e.FullName.Contains(q) || e.Code.Contains(q) || e.Designation.Contains(q) || e.Department.Contains(q) || e.Phone.Contains(q) || e.Email.Contains(q));
        }
        var onLeave = await db.LeaveRequests.AsNoTracking().Where(l => l.Status == "approved" && l.From <= today && l.To >= today).Select(l => l.EmployeeId).Distinct().ToListAsync();
        var active = db.Employees.Where(e => e.Status == "active");
        return View(new EmployeeListVm
        {
            Employees = await query.OrderBy(e => e.FullName).ToListAsync(),
            Status = status,
            Q = q,
            Active = await active.CountAsync(),
            Left = await db.Employees.CountAsync(e => e.Status == "left"),
            MonthlyPayroll = await active.SumAsync(e => e.BasicSalary + e.Allowance),
            PendingLeave = await db.LeaveRequests.CountAsync(l => l.Status == "pending"),
            OnLeaveToday = onLeave.Count,
            OnLeaveIds = onLeave.ToHashSet(),
            MealsToday = await db.MealEntries.Where(m => m.Date == today).SumAsync(m => (int?)m.Count) ?? 0,
        });
    }

    public async Task<IActionResult> Profile(int id)
    {
        var e = await db.Employees.AsNoTracking()
            .Include(x => x.Salaries.OrderByDescending(s => s.Month).Take(12))
            .Include(x => x.Leaves.OrderByDescending(l => l.From))
            .Include(x => x.Letters.OrderByDescending(l => l.IssuedOn).ThenByDescending(l => l.Id))
            .AsSplitQuery().FirstOrDefaultAsync(x => x.Id == id);
        if (e is null) return NotFound();
        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);
        return View(new EmployeeProfileVm
        {
            Employee = e,
            LeaveUsed = Hr.LeaveUsed(e.Leaves, today.Year),
            MealsThisMonth = await db.MealEntries.Where(m => m.EmployeeId == id && m.Date >= monthStart && m.Date < monthStart.AddMonths(1)).SumAsync(m => (int?)m.Count) ?? 0,
            MealRate = await Hr.MealRateAsync(db),
            OnLeaveToday = e.Leaves.Any(l => l.Status == "approved" && l.From <= today && l.To >= today),
            Tasks = await db.WorkTasks.AsNoTracking().Where(t => t.EmployeeId == id && t.Status != "done")
                .OrderBy(t => t.DueDate == null).ThenBy(t => t.DueDate).ToListAsync(),
        });
    }

    public async Task<IActionResult> Create()
    {
        var next = (await db.Employees.MaxAsync(e => (int?)e.Id) ?? 0) + 1;
        return View("Edit", new Employee { Code = $"EMP-{next:000}" });
    }

    [HttpPost]
    public async Task<IActionResult> Create(Employee model)
    {
        await ValidateAsync(model);
        if (!ModelState.IsValid) return View("Edit", model);
        model.Id = 0;
        model.CreatedAt = model.UpdatedAt = DateTime.UtcNow;
        (model.PortalEnabled, model.PortalPasswordHash, model.PortalStamp, model.PortalMustChangePassword, model.PortalLastLoginAt, model.SelfUpdatedAt) =
            (false, null, null, false, null, null);
        db.Employees.Add(model);
        await db.SaveChangesAsync();
        TempData["ok"] = $"Employee “{model.FullName}” added.";
        return RedirectToAction(nameof(Profile), new { id = model.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var e = await db.Employees.FindAsync(id);
        return e is null ? NotFound() : View(e);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Employee model)
    {
        model.Id = id;
        await ValidateAsync(model);
        if (!ModelState.IsValid) return View(model);
        var e = await db.Employees.FindAsync(id);
        if (e is null) return NotFound();
        model.CreatedAt = e.CreatedAt;
        model.UpdatedAt = DateTime.UtcNow;
        // Platform login fields are only changed by the access buttons, never by this form.
        (model.PortalEnabled, model.PortalPasswordHash, model.PortalStamp, model.PortalMustChangePassword, model.PortalLastLoginAt, model.SelfUpdatedAt) =
            (e.PortalEnabled, e.PortalPasswordHash, e.PortalStamp, e.PortalMustChangePassword, e.PortalLastLoginAt, e.SelfUpdatedAt);
        db.Entry(e).CurrentValues.SetValues(model);
        // Someone who left can't keep logging in.
        if (e.Status == "left" && e.PortalEnabled) { e.PortalEnabled = false; e.PortalStamp = Guid.NewGuid().ToString("N"); }
        await db.SaveChangesAsync();
        TempData["ok"] = $"Profile of “{e.FullName}” saved.";
        return RedirectToAction(nameof(Profile), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var e = await db.Employees.FindAsync(id);
        if (e is null) return NotFound();
        db.Employees.Remove(e);
        await db.SaveChangesAsync();
        TempData["ok"] = $"“{e.FullName}” and all their salary, leave, lunch and letter records were deleted.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Gives Employee-platform access (or resets the password): makes a temporary password that is shown to you once.</summary>
    [HttpPost]
    public async Task<IActionResult> PortalAccess(int id)
    {
        var e = await db.Employees.FindAsync(id);
        if (e is null) return NotFound();
        if (e.Status != "active") { TempData["err"] = "Only active employees can use the Employee platform."; return RedirectToAction(nameof(Profile), new { id }); }
        if (string.IsNullOrWhiteSpace(e.Code) && string.IsNullOrWhiteSpace(e.Email))
        {
            TempData["err"] = "Give this employee an Employee ID or an email first — they log in with it.";
            return RedirectToAction(nameof(Profile), new { id });
        }
        var temp = EmployeeAccounts.TempPassword();
        e.PortalPasswordHash = EmployeeAccounts.Hash(e, temp);
        e.PortalEnabled = true;
        e.PortalMustChangePassword = true;
        e.PortalStamp = Guid.NewGuid().ToString("N"); // logs out any old session
        await db.SaveChangesAsync();
        TempData["portalPw"] = temp;
        TempData["ok"] = $"{e.FullName} can now log in to the Employee platform.";
        return RedirectToAction(nameof(Profile), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> PortalOff(int id)
    {
        var e = await db.Employees.FindAsync(id);
        if (e is null) return NotFound();
        e.PortalEnabled = false;
        e.PortalPasswordHash = null;
        e.PortalStamp = Guid.NewGuid().ToString("N");
        await db.SaveChangesAsync();
        TempData["ok"] = $"{e.FullName} can no longer log in to the Employee platform (logged out everywhere).";
        return RedirectToAction(nameof(Profile), new { id });
    }

    async Task ValidateAsync(Employee m)
    {
        m.FullName = m.FullName.Trim();
        m.Email = m.Email.Trim();
        m.Code = m.Code.Trim();
        if (m.Status is not ("active" or "left")) m.Status = "active";
        if (m.Email.Length > 0 && !MailAddress.TryCreate(m.Email, out _))
            ModelState.AddModelError(nameof(Employee.Email), "This isn't a valid email address.");
        if (m.BasicSalary < 0) ModelState.AddModelError(nameof(Employee.BasicSalary), "Salary can't be negative.");
        if (m.Allowance < 0) ModelState.AddModelError(nameof(Employee.Allowance), "Allowance can't be negative.");
        if (m.LeaveDaysPerYear is < 0 or > 365) ModelState.AddModelError(nameof(Employee.LeaveDaysPerYear), "Use a number from 0 to 365.");
        if (m.Code.Length > 0 && await db.Employees.AnyAsync(e => e.Code == m.Code && e.Id != m.Id))
            ModelState.AddModelError(nameof(Employee.Code), $"The ID “{m.Code}” is already used by another employee.");
        // Email is also a login name on the Employee platform, so it must be unique.
        if (m.Email.Length > 0 && await db.Employees.AnyAsync(e => e.Email == m.Email && e.Id != m.Id))
            ModelState.AddModelError(nameof(Employee.Email), "Another employee already uses this email.");
    }
}

// ─────────────────────────── Salary ───────────────────────────

public class SalaryVm
{
    public DateTime Month { get; set; }
    public List<SalaryPayment> Payments { get; set; } = [];
    public List<Employee> Missing { get; set; } = [];
    public decimal MealRate { get; set; }
}

/// <summary>Company → Salary: one payroll sheet per month. Prepare it, adjust bonus / deductions, mark paid, print payslips.</summary>
public class SalaryController(CmsDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? month)
    {
        var m = Hr.ParseMonth(month);
        var end = m.AddMonths(1);
        return View(new SalaryVm
        {
            Month = m,
            Payments = await db.SalaryPayments.AsNoTracking().Include(p => p.Employee).Where(p => p.Month == m).OrderBy(p => p.Employee!.FullName).ToListAsync(),
            Missing = await db.Employees.AsNoTracking()
                .Where(e => e.Status == "active" && e.JoinDate < end && !db.SalaryPayments.Any(p => p.EmployeeId == e.Id && p.Month == m))
                .OrderBy(e => e.FullName).ToListAsync(),
            MealRate = await Hr.MealRateAsync(db),
        });
    }

    /// <summary>Adds a salary row for every active employee who doesn't have one yet, and refreshes lunch costs on unpaid rows.</summary>
    [HttpPost]
    public async Task<IActionResult> Generate(string? month)
    {
        var m = Hr.ParseMonth(month);
        var end = m.AddMonths(1);
        var rate = await Hr.MealRateAsync(db);
        var meals = await db.MealEntries.Where(x => x.Date >= m && x.Date < end)
            .GroupBy(x => x.EmployeeId).Select(g => new { g.Key, Total = g.Sum(x => x.Count) }).ToDictionaryAsync(x => x.Key, x => x.Total);
        var existing = await db.SalaryPayments.Where(p => p.Month == m).ToListAsync();
        var added = 0;
        foreach (var e in await db.Employees.Where(e => e.Status == "active" && e.JoinDate < end).ToListAsync())
        {
            if (existing.Any(p => p.EmployeeId == e.Id)) continue;
            var count = meals.GetValueOrDefault(e.Id);
            db.SalaryPayments.Add(new SalaryPayment
            {
                EmployeeId = e.Id, Month = m, Basic = e.BasicSalary, Allowance = e.Allowance,
                MealCount = count, MealDeduction = count * rate,
            });
            added++;
        }
        foreach (var p in existing.Where(p => p.Status == "unpaid"))
        {
            p.MealCount = meals.GetValueOrDefault(p.EmployeeId);
            p.MealDeduction = p.MealCount * rate;
        }
        await db.SaveChangesAsync();
        TempData["ok"] = added > 0 ? $"Payroll for {m:MMMM yyyy} prepared for {added} employee{(added == 1 ? "" : "s")}." : $"Lunch costs for {m:MMMM yyyy} refreshed.";
        return RedirectToAction(nameof(Index), new { month = Hr.MonthKey(m) });
    }

    [HttpPost]
    public async Task<IActionResult> Update(int id, decimal basic, decimal allowance, decimal bonus, decimal deduction, decimal mealDeduction, string? note)
    {
        var p = await db.SalaryPayments.Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();
        if (new[] { basic, allowance, bonus, deduction, mealDeduction }.Any(v => v < 0))
            TempData["err"] = "Amounts can't be negative.";
        else
        {
            (p.Basic, p.Allowance, p.Bonus, p.Deduction, p.MealDeduction, p.Note) = (basic, allowance, bonus, deduction, mealDeduction, (note ?? "").Trim());
            await db.SaveChangesAsync();
            TempData["ok"] = $"Salary of {p.Employee?.FullName} updated. Net pay {Hr.Money(p.Net)}.";
        }
        return RedirectToAction(nameof(Index), new { month = Hr.MonthKey(p.Month) });
    }

    [HttpPost]
    public async Task<IActionResult> Pay(int id, string? method, DateTime? paidOn)
    {
        var p = await db.SalaryPayments.Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();
        p.Status = "paid";
        p.Method = (method ?? "").Trim();
        p.PaidOn = paidOn ?? DateTime.Today;
        await db.SaveChangesAsync();
        TempData["ok"] = $"{p.Employee?.FullName}'s salary ({Hr.Money(p.Net)}) marked as paid.";
        return RedirectToAction(nameof(Index), new { month = Hr.MonthKey(p.Month) });
    }

    [HttpPost]
    public async Task<IActionResult> PayAll(string? month, string? method)
    {
        var m = Hr.ParseMonth(month);
        var list = await db.SalaryPayments.Where(p => p.Month == m && p.Status == "unpaid").ToListAsync();
        foreach (var p in list) { p.Status = "paid"; p.PaidOn = DateTime.Today; p.Method = (method ?? "").Trim(); }
        await db.SaveChangesAsync();
        TempData["ok"] = $"{list.Count} salar{(list.Count == 1 ? "y" : "ies")} for {m:MMMM yyyy} marked as paid.";
        return RedirectToAction(nameof(Index), new { month = Hr.MonthKey(m) });
    }

    [HttpPost]
    public async Task<IActionResult> Unpay(int id)
    {
        var p = await db.SalaryPayments.FindAsync(id);
        if (p is null) return NotFound();
        p.Status = "unpaid";
        p.PaidOn = null;
        await db.SaveChangesAsync();
        TempData["ok"] = "Marked as unpaid again.";
        return RedirectToAction(nameof(Index), new { month = Hr.MonthKey(p.Month) });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await db.SalaryPayments.FindAsync(id);
        if (p is null) return NotFound();
        db.SalaryPayments.Remove(p);
        await db.SaveChangesAsync();
        TempData["ok"] = "Salary row removed.";
        return RedirectToAction(nameof(Index), new { month = Hr.MonthKey(p.Month) });
    }

    /// <summary>Printable payslip (Ctrl+P → Save as PDF).</summary>
    public async Task<IActionResult> Slip(int id)
    {
        var p = await db.SalaryPayments.AsNoTracking().Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();
        ViewBag.Company = await Hr.CompanyAsync(db);
        ViewBag.Address = await Hr.GetAsync(db, Hr.AddressKey);
        return View(p);
    }
}

// ─────────────────────────── Leave ───────────────────────────

public class LeaveVm
{
    public List<LeaveRequest> Requests { get; set; } = [];
    public List<Employee> Employees { get; set; } = [];
    public string Status { get; set; } = "pending";
    public Dictionary<string, int> Counts { get; set; } = [];
    public Dictionary<int, int> UsedThisYear { get; set; } = [];
}

/// <summary>Company → Leave: record leave applications and approve or reject them.</summary>
public class LeaveController(CmsDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? status, int? employee)
    {
        status = status is "approved" or "rejected" or "all" ? status : "pending";
        var q = db.LeaveRequests.AsNoTracking().Include(l => l.Employee).AsQueryable();
        if (status != "all") q = q.Where(l => l.Status == status);
        if (employee is int eid) q = q.Where(l => l.EmployeeId == eid);
        var year = DateTime.Today.Year;
        var yearLeaves = await db.LeaveRequests.AsNoTracking().Where(l => l.Status == "approved" && l.From.Year <= year && l.To.Year >= year).ToListAsync();
        return View(new LeaveVm
        {
            Status = status,
            Requests = await (status == "pending" ? q.OrderBy(l => l.From) : q.OrderByDescending(l => l.From)).ToListAsync(),
            Employees = await db.Employees.AsNoTracking().Where(e => e.Status == "active").OrderBy(e => e.FullName).ToListAsync(),
            Counts = await db.LeaveRequests.GroupBy(l => l.Status).Select(g => new { g.Key, C = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.C),
            UsedThisYear = yearLeaves.GroupBy(l => l.EmployeeId).ToDictionary(g => g.Key, g => Hr.LeaveUsed(g, year)),
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(int employeeId, string? type, DateTime? from, DateTime? to, string? reason, bool approve, string? back)
    {
        var e = await db.Employees.FindAsync(employeeId);
        if (e is null) { TempData["err"] = "Choose an employee."; return Back(back); }
        if (from is null || to is null || to < from) { TempData["err"] = "Choose a start date and an end date (the end can't be before the start)."; return Back(back); }
        var l = new LeaveRequest
        {
            EmployeeId = e.Id,
            Type = Hr.LeaveTypes.Any(t => t.Value == type) ? type! : "casual",
            From = from.Value.Date, To = to.Value.Date,
            Reason = (reason ?? "").Trim(),
            Status = approve ? "approved" : "pending",
            DecidedAt = approve ? DateTime.UtcNow : null,
        };
        db.LeaveRequests.Add(l);
        await db.SaveChangesAsync();
        TempData["ok"] = $"{l.Days}-day {Hr.LeaveName(l.Type).ToLowerInvariant()} for {e.FullName} {(approve ? "added as approved" : "added — waiting for your decision")}.";
        return Back(back);
    }

    [HttpPost]
    public async Task<IActionResult> Decide(int id, string decision, string? note, string? back)
    {
        var l = await db.LeaveRequests.Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id);
        if (l is null) return NotFound();
        l.Status = decision is "approved" or "rejected" ? decision : "pending";
        l.DecisionNote = (note ?? "").Trim();
        l.DecidedAt = l.Status == "pending" ? null : DateTime.UtcNow;
        await db.SaveChangesAsync();
        TempData["ok"] = $"Leave of {l.Employee?.FullName} ({l.From:d MMM}{(l.Days > 1 ? $" – {l.To:d MMM}" : "")}) {(l.Status == "pending" ? "moved back to pending" : l.Status)}.";
        return Back(back);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, string? back)
    {
        var l = await db.LeaveRequests.FindAsync(id);
        if (l is null) return NotFound();
        db.LeaveRequests.Remove(l);
        await db.SaveChangesAsync();
        TempData["ok"] = "Leave application deleted.";
        return Back(back);
    }

    IActionResult Back(string? back) => Url.IsLocalUrl(back) ? Redirect(back!) : RedirectToAction(nameof(Index));
}

// ─────────────────────────── Lunch meals ───────────────────────────

public class MealsVm
{
    public DateTime Month { get; set; }
    public List<Employee> Employees { get; set; } = [];
    public Dictionary<(int Emp, int Day), int> Counts { get; set; } = [];
    public HashSet<(int Emp, int Day)> OnLeave { get; set; } = [];
    public decimal Rate { get; set; }
}

/// <summary>Company → Lunch meals: a month sheet (employees × days). Totals feed the salary sheet as a lunch deduction.</summary>
public class MealsController(CmsDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? month)
    {
        var m = Hr.ParseMonth(month);
        var end = m.AddMonths(1);
        var entries = await db.MealEntries.AsNoTracking().Where(x => x.Date >= m && x.Date < end).ToListAsync();
        var withMeals = entries.Select(x => x.EmployeeId).Distinct().ToList();
        var emps = await db.Employees.AsNoTracking()
            .Where(e => (e.Status == "active" && e.LunchEnabled && e.JoinDate < end) || withMeals.Contains(e.Id))
            .OrderBy(e => e.FullName).ToListAsync();
        var leaves = await db.LeaveRequests.AsNoTracking().Where(l => l.Status == "approved" && l.From < end && l.To >= m).ToListAsync();
        var onLeave = new HashSet<(int, int)>();
        foreach (var l in leaves)
            for (var d = l.From < m ? m : l.From; d <= l.To && d < end; d = d.AddDays(1)) onLeave.Add((l.EmployeeId, d.Day));
        return View(new MealsVm
        {
            Month = m,
            Employees = emps,
            Counts = entries.ToDictionary(x => (x.EmployeeId, x.Date.Day), x => x.Count),
            OnLeave = onLeave,
            Rate = await Hr.MealRateAsync(db),
        });
    }

    public override async Task OnActionExecutionAsync(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext ctx, Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate next)
    {
        ViewBag.Cutoff = (await EmployeeAccounts.LunchCutoffAsync(db)).ToString(@"hh\:mm");
        await next();
    }

    /// <summary>Saves the whole month sheet. Inputs are named m[{employeeId}_{day}].</summary>
    [HttpPost, RequestFormLimits(ValueCountLimit = 20000)]
    public async Task<IActionResult> Save(string? month, Dictionary<string, string> m)
    {
        var start = Hr.ParseMonth(month);
        var end = start.AddMonths(1);
        var existing = await db.MealEntries.Where(x => x.Date >= start && x.Date < end).ToDictionaryAsync(x => (x.EmployeeId, x.Date.Day));
        var valid = (await db.Employees.Select(e => e.Id).ToListAsync()).ToHashSet();
        foreach (var (key, raw) in m)
        {
            var parts = key.Split('_');
            if (parts.Length != 2 || !int.TryParse(parts[0], out var emp) || !int.TryParse(parts[1], out var day) || !valid.Contains(emp)) continue;
            if (day < 1 || day > DateTime.DaysInMonth(start.Year, start.Month)) continue;
            var count = int.TryParse(raw, out var c) ? Math.Clamp(c, 0, 20) : 0;
            if (existing.TryGetValue((emp, day), out var row))
            {
                if (count == 0) db.MealEntries.Remove(row); else row.Count = count;
            }
            else if (count > 0) db.MealEntries.Add(new MealEntry { EmployeeId = emp, Date = start.AddDays(day - 1), Count = count });
        }
        await db.SaveChangesAsync();
        TempData["ok"] = $"Lunch sheet for {start:MMMM yyyy} saved.";
        return RedirectToAction(nameof(Index), new { month = Hr.MonthKey(start) });
    }

    /// <summary>One click: 1 meal today for everyone who takes lunch and isn't on leave (skips anyone already filled in).</summary>
    [HttpPost]
    public async Task<IActionResult> Today()
    {
        var today = DateTime.Today;
        var onLeave = await db.LeaveRequests.Where(l => l.Status == "approved" && l.From <= today && l.To >= today).Select(l => l.EmployeeId).ToListAsync();
        var done = await db.MealEntries.Where(x => x.Date == today).Select(x => x.EmployeeId).ToListAsync();
        var ids = await db.Employees.Where(e => e.Status == "active" && e.LunchEnabled && e.JoinDate <= today && !onLeave.Contains(e.Id) && !done.Contains(e.Id)).Select(e => e.Id).ToListAsync();
        foreach (var id in ids) db.MealEntries.Add(new MealEntry { EmployeeId = id, Date = today, Count = 1 });
        await db.SaveChangesAsync();
        TempData["ok"] = ids.Count > 0 ? $"Lunch marked for {ids.Count} employee{(ids.Count == 1 ? "" : "s")} today." : "Everyone is already marked for today.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Rate(decimal rate, string? cutoff, string? month)
    {
        if (rate < 0) TempData["err"] = "The price can't be negative.";
        else
        {
            await Hr.SetAsync(db, Hr.MealRateKey, Hr.Num(rate), "Lunch price per meal (employee pays)");
            if (TimeSpan.TryParseExact(cutoff, @"hh\:mm", System.Globalization.CultureInfo.InvariantCulture, out var c))
                await Hr.SetAsync(db, EmployeeAccounts.LunchCutoffKey, c.ToString(@"hh\:mm"), "Employees can change today's lunch until");
            await db.SaveChangesAsync();
            TempData["ok"] = rate == 0 ? "Lunch is now free (nothing is taken from salary)." : $"Employees now pay {Hr.Money(rate)} per lunch. Click “Prepare payroll” on the Salary page to refresh unpaid salaries.";
        }
        return RedirectToAction(nameof(Index), new { month });
    }
}

// ─────────────────────────── Letters ───────────────────────────

public class LetterFormVm
{
    public EmployeeLetter Letter { get; set; } = new();
    public List<Employee> Employees { get; set; } = [];
}

/// <summary>Company → Letters: appreciation, congratulation, warning, show-cause, disciplinary letters. Print or email them.</summary>
public class LettersController(CmsDbContext db, Mailer mailer) : Controller
{
    public async Task<IActionResult> Index(string? kind)
    {
        var q = db.EmployeeLetters.AsNoTracking().Include(l => l.Employee).AsQueryable();
        if (kind is "good" or "bad") { var keys = Hr.LetterKinds.Where(k => k.Tone == kind).Select(k => k.Value).ToList(); q = q.Where(l => keys.Contains(l.Kind)); }
        ViewBag.Kind = kind;
        ViewBag.Company = await Hr.GetAsync(db, Hr.CompanyKey);
        ViewBag.Address = await Hr.GetAsync(db, Hr.AddressKey);
        return View(await q.OrderByDescending(l => l.IssuedOn).ThenByDescending(l => l.Id).ToListAsync());
    }

    public async Task<IActionResult> Create(int? employeeId, string? kind)
    {
        kind = Hr.Templates.ContainsKey(kind ?? "") ? kind! : "appreciation";
        var t = Hr.Templates[kind];
        return View(new LetterFormVm
        {
            Letter = new EmployeeLetter { EmployeeId = employeeId ?? 0, Kind = kind, Subject = t.Subject, Body = t.Body },
            Employees = await ActiveEmployees(),
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([Bind(Prefix = "Letter")] EmployeeLetter model, bool send)
    {
        var e = await db.Employees.FindAsync(model.EmployeeId);
        if (e is null) ModelState.AddModelError("Letter.EmployeeId", "Choose who the letter is for.");
        if (string.IsNullOrWhiteSpace(model.Subject)) ModelState.AddModelError("Letter.Subject", "Write a subject.");
        if (string.IsNullOrWhiteSpace(model.Body)) ModelState.AddModelError("Letter.Body", "Write the letter.");
        if (!ModelState.IsValid) return View(new LetterFormVm { Letter = model, Employees = await ActiveEmployees() });

        var company = await Hr.CompanyAsync(db);
        model.Id = 0;
        if (!Hr.LetterKinds.Any(k => k.Value == model.Kind)) model.Kind = "other";
        model.Subject = Hr.Fill(model.Subject.Trim(), e!, company, model.IssuedOn);
        model.Body = Hr.Fill(model.Body.Trim(), e!, company, model.IssuedOn);
        model.CreatedAt = DateTime.UtcNow;
        db.EmployeeLetters.Add(model);
        await db.SaveChangesAsync();

        if (send) await SendAsync(model, e!, company);
        else TempData["ok"] = $"Letter “{model.Subject}” saved for {e!.FullName}.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var l = await db.EmployeeLetters.AsNoTracking().Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id);
        if (l is null) return NotFound();
        ViewBag.Company = await Hr.CompanyAsync(db);
        ViewBag.Address = await Hr.GetAsync(db, Hr.AddressKey);
        ViewBag.MailReady = (await mailer.SettingsAsync()).IsReady;
        return View(l);
    }

    /// <summary>The letter on its own page, ready to print or save as PDF.</summary>
    public async Task<IActionResult> Print(int id)
    {
        var l = await db.EmployeeLetters.AsNoTracking().Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id);
        if (l is null) return NotFound();
        ViewBag.Company = await Hr.CompanyAsync(db);
        ViewBag.Address = await Hr.GetAsync(db, Hr.AddressKey);
        return View(l);
    }

    [HttpPost]
    public async Task<IActionResult> Send(int id)
    {
        var l = await db.EmployeeLetters.Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id);
        if (l?.Employee is null) return NotFound();
        await SendAsync(l, l.Employee, await Hr.CompanyAsync(db));
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var l = await db.EmployeeLetters.FindAsync(id);
        if (l is null) return NotFound();
        db.EmployeeLetters.Remove(l);
        await db.SaveChangesAsync();
        TempData["ok"] = $"Letter “{l.Subject}” deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Letterhead(string? company, string? address)
    {
        await Hr.SetAsync(db, Hr.CompanyKey, (company ?? "").Trim(), "Company name (letters, payslips)");
        await Hr.SetAsync(db, Hr.AddressKey, (address ?? "").Trim(), "Company address (letters, payslips)");
        await db.SaveChangesAsync();
        TempData["ok"] = "Letterhead saved. It shows on every letter and payslip.";
        return RedirectToAction(nameof(Index));
    }

    Task<List<Employee>> ActiveEmployees() =>
        db.Employees.AsNoTracking().Where(e => e.Status == "active").OrderBy(e => e.FullName).ToListAsync();

    /// <summary>Emails the letter (plain text) through Inbox → Mail settings, and keeps a copy in the Inbox's Sent folder.</summary>
    async Task SendAsync(EmployeeLetter l, Employee e, string company)
    {
        if (string.IsNullOrWhiteSpace(e.Email))
        {
            TempData["err"] = $"{e.FullName} has no email address. Add one on their profile, then send again.";
            return;
        }
        var settings = await mailer.SettingsAsync();
        var body = $"{l.Body}\n\n{company}\n{l.IssuedOn:d MMMM yyyy}";
        var log = new OutgoingMail { To = e.Email, Subject = l.Subject, Body = body };
        try
        {
            await mailer.SendAsync(settings, [new MailAddress(e.Email, e.FullName)], [], l.Subject, body);
            l.EmailedAt = DateTime.UtcNow;
            l.EmailError = null;
            TempData["ok"] = $"Letter emailed to {e.FullName} ({e.Email}).";
        }
        catch (Exception ex)
        {
            l.EmailError = ex.Message.Length > 1000 ? ex.Message[..1000] : ex.Message;
            log.Status = "failed";
            log.Error = l.EmailError;
            TempData["err"] = $"The letter is saved, but the email wasn't sent: {ex.Message}";
        }
        db.OutgoingMails.Add(log);
        await db.SaveChangesAsync();
    }
}
