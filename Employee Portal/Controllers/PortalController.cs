using System.Net.Mail;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using PortfolioCms.Data;
using PortfolioCms.Infrastructure;
using EmployeePortal.Infrastructure;
using PortfolioCms.Models;

namespace EmployeePortal.Controllers;

public class PortalHomeVm
{
    public int LeaveUsed { get; set; }
    public List<LeaveRequest> OpenLeaves { get; set; } = [];
    public SalaryPayment? LastSalary { get; set; }
    public int MealsThisMonth { get; set; }
    public decimal MealRate { get; set; }
    public bool LunchToday { get; set; }
    public bool LunchTodayEditable { get; set; }
    public TimeSpan Cutoff { get; set; }
    public bool OnLeaveToday { get; set; }
    public List<EmployeeLetter> Letters { get; set; } = [];
    public List<WorkTask> Tasks { get; set; } = [];
}

public class PortalLunchVm
{
    public DateTime Month { get; set; }
    public Dictionary<int, int> Counts { get; set; } = [];
    public HashSet<int> LeaveDays { get; set; } = [];
    public decimal Rate { get; set; }
    public TimeSpan Cutoff { get; set; }
}

public record PortalProfileForm(string? Phone, string? Email, string? Address, string? EmergencyContact, DateTime? BirthDate, string? BloodGroup);

/// <summary>
/// The Employee Portal (its own app, http://localhost:5181): each employee logs in to see and update their own details, apply for leave,
/// see salary and payslips, choose lunch days, read letters, and change their settings. They only ever see their own records.
/// </summary>
public class PortalController(CmsDbContext db, IWebHostEnvironment env, IConfiguration config) : Controller
{
    /// <summary>The logged-in employee (loaded for every page except login).</summary>
    Employee Me = null!;
    string CmsRoot => PortalSite.CmsWebRoot(config, env);

    static readonly string[] AllowedWhileMustChange = [nameof(Settings), nameof(Password), nameof(Logout), nameof(Login)];

    public override async Task OnActionExecutionAsync(ActionExecutingContext ctx, ActionExecutionDelegate next)
    {
        var action = (string?)ctx.RouteData.Values["action"] ?? "";
        ViewBag.Company = await Hr.CompanyAsync(db);
        if (int.TryParse(User.FindFirst(PortalSite.IdClaim)?.Value, out var id))
        {
            Me = (await db.Employees.FirstOrDefaultAsync(e => e.Id == id))!;
            if (Me is null) { ctx.Result = Redirect("/login"); return; }
            ViewBag.Me = Me;
            ViewBag.UnreadLetters = await db.EmployeeLetters.CountAsync(l => l.EmployeeId == id && l.ReadAt == null);
            ViewBag.NewTasks = await db.WorkTasks.CountAsync(t => t.EmployeeId == id && t.LastActivityBy == "admin" && (t.EmployeeSeenAt == null || t.LastActivityAt > t.EmployeeSeenAt));
            // A temporary password from the admin must be replaced before anything else.
            if (Me.PortalMustChangePassword && !AllowedWhileMustChange.Contains(action, StringComparer.OrdinalIgnoreCase))
            {
                ctx.Result = RedirectToAction(nameof(Settings));
                return;
            }
        }
        await next();
    }

    // ───────── Login ─────────

    [AllowAnonymous]
    public async Task<IActionResult> Login(string? returnUrl)
    {
        if ((await HttpContext.AuthenticateAsync(PortalSite.Scheme)).Succeeded) return RedirectToAction(nameof(Index));
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [AllowAnonymous, HttpPost, EnableRateLimiting("login")]
    public async Task<IActionResult> Login(string? userName, string? password, string? returnUrl)
    {
        var u = (userName ?? "").Trim();
        var e = u.Length == 0 ? null : await db.Employees.FirstOrDefaultAsync(x => (x.Code == u || x.Email == u) && x.PortalEnabled && x.Status == "active");
        if (e is null || !EmployeeAccounts.Verify(e, password ?? ""))
        {
            ViewBag.Error = "Wrong ID / email or password. If you forgot your password, ask the office to reset it.";
            ViewBag.UserName = u;
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }
        e.PortalStamp ??= Guid.NewGuid().ToString("N");
        e.PortalLastLoginAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await SignInAsync(e);
        if (e.PortalMustChangePassword) return RedirectToAction(nameof(Settings));
        return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(PortalSite.Scheme);
        return RedirectToAction(nameof(Login));
    }

    Task SignInAsync(Employee e) => HttpContext.SignInAsync(PortalSite.Scheme,
        new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, e.FullName), new Claim(PortalSite.IdClaim, e.Id.ToString()), new Claim(PortalSite.StampClaim, e.PortalStamp ?? "")],
            PortalSite.Scheme)),
        new AuthenticationProperties { IsPersistent = true });

    // ───────── Home ─────────

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var month = new DateTime(today.Year, today.Month, 1);
        var leaves = await db.LeaveRequests.AsNoTracking().Where(l => l.EmployeeId == Me.Id).ToListAsync();
        var cutoff = await EmployeeAccounts.LunchCutoffAsync(db);
        return View(new PortalHomeVm
        {
            LeaveUsed = Hr.LeaveUsed(leaves, today.Year),
            OpenLeaves = leaves.Where(l => l.To >= today && l.Status != "rejected").OrderBy(l => l.From).Take(5).ToList(),
            OnLeaveToday = leaves.Any(l => l.Status == "approved" && l.From <= today && l.To >= today),
            LastSalary = await db.SalaryPayments.AsNoTracking().Where(s => s.EmployeeId == Me.Id).OrderByDescending(s => s.Month).FirstOrDefaultAsync(),
            MealsThisMonth = await db.MealEntries.Where(m => m.EmployeeId == Me.Id && m.Date >= month && m.Date < month.AddMonths(1)).SumAsync(m => (int?)m.Count) ?? 0,
            MealRate = await Hr.MealRateAsync(db),
            LunchToday = await db.MealEntries.AnyAsync(m => m.EmployeeId == Me.Id && m.Date == today && m.Count > 0),
            LunchTodayEditable = EmployeeAccounts.LunchEditable(today, cutoff),
            Cutoff = cutoff,
            Letters = await db.EmployeeLetters.AsNoTracking().Where(l => l.EmployeeId == Me.Id).OrderByDescending(l => l.IssuedOn).ThenByDescending(l => l.Id).Take(4).ToListAsync(),
            Tasks = await db.WorkTasks.AsNoTracking().Where(t => t.EmployeeId == Me.Id && t.Status != "done")
                .OrderBy(t => t.DueDate == null).ThenBy(t => t.DueDate).Take(5).ToListAsync(),
        });
    }

    // ───────── My profile ─────────

    public IActionResult Profile() => View(Me);

    [HttpPost]
    public async Task<IActionResult> Profile(PortalProfileForm f)
    {
        var email = (f.Email ?? "").Trim();
        string? error =
            email.Length > 0 && !MailAddress.TryCreate(email, out _) ? "That email address isn't valid."
            : email.Length > 200 ? "The email is too long."
            : email.Length > 0 && await db.Employees.AnyAsync(e => e.Email == email && e.Id != Me.Id) ? "Another employee already uses this email."
            : f.BirthDate is DateTime b && (b > DateTime.Today.AddYears(-14) || b < DateTime.Today.AddYears(-100)) ? "Check your date of birth."
            : null;
        if (error is not null) { TempData["err"] = error; return RedirectToAction(nameof(Profile)); }

        static string Cut(string? s, int max) { s = (s ?? "").Trim(); return s.Length > max ? s[..max] : s; }
        Me.Phone = Cut(f.Phone, 40);
        Me.Email = email;
        Me.Address = Cut(f.Address, 300);
        Me.EmergencyContact = Cut(f.EmergencyContact, 200);
        Me.BirthDate = f.BirthDate?.Date;
        Me.BloodGroup = Hr.BloodGroups.Contains(f.BloodGroup ?? "") ? f.BloodGroup! : "";
        Me.SelfUpdatedAt = Me.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        TempData["ok"] = "Your details are saved. The office can see the changes.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost, RequestSizeLimit(16 * 1024 * 1024), RequestFormLimits(MultipartBodyLengthLimit = 16 * 1024 * 1024)]
    public async Task<IActionResult> Photo(IFormFile? photo)
    {
        var (url, error) = await PortalSite.SavePhotoAsync(photo, Me.Id, CmsRoot);
        if (error is not null) { TempData["err"] = error; return RedirectToAction(nameof(Profile)); }
        PortalSite.DeleteOwnPhoto(Me.PhotoUrl, CmsRoot);
        Me.PhotoUrl = url;
        Me.SelfUpdatedAt = Me.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        TempData["ok"] = "Photo updated.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    public async Task<IActionResult> RemovePhoto()
    {
        PortalSite.DeleteOwnPhoto(Me.PhotoUrl, CmsRoot);
        Me.PhotoUrl = null;
        Me.SelfUpdatedAt = Me.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        TempData["ok"] = "Photo removed.";
        return RedirectToAction(nameof(Profile));
    }

    // ───────── Leave ─────────

    public async Task<IActionResult> Leave()
    {
        var leaves = await db.LeaveRequests.AsNoTracking().Where(l => l.EmployeeId == Me.Id).OrderByDescending(l => l.From).ToListAsync();
        ViewBag.Used = Hr.LeaveUsed(leaves, DateTime.Today.Year);
        return View(leaves);
    }

    [HttpPost]
    public async Task<IActionResult> ApplyLeave(string? type, DateTime? from, DateTime? to, string? reason)
    {
        var today = DateTime.Today;
        reason = (reason ?? "").Trim();
        string? error =
            from is null || to is null ? "Choose the first and last day of your leave."
            : to < from ? "The last day can't be before the first day."
            : from < today.AddDays(-30) ? "You can only apply for leave from the last 30 days onwards."
            : to > today.AddYears(1) ? "You can apply at most one year ahead."
            : (to.Value - from.Value).Days > 180 ? "One application can be at most 180 days."
            : reason.Length == 0 ? "Write a short reason."
            : null;
        if (error is null && await db.LeaveRequests.AnyAsync(l => l.EmployeeId == Me.Id && l.Status != "rejected" && l.From <= to && l.To >= from))
            error = "You already have a leave application for some of these days.";
        if (error is not null) { TempData["err"] = error; return RedirectToAction(nameof(Leave)); }

        var l = new LeaveRequest
        {
            EmployeeId = Me.Id,
            Type = Hr.LeaveTypes.Any(t => t.Value == type) ? type! : "casual",
            From = from!.Value.Date, To = to!.Value.Date,
            Reason = reason.Length > 1000 ? reason[..1000] : reason,
            AppliedByEmployee = true,
        };
        db.LeaveRequests.Add(l);
        await db.SaveChangesAsync();
        TempData["ok"] = $"Leave application sent ({l.Days} day{(l.Days == 1 ? "" : "s")}). You'll see here when it's approved.";
        return RedirectToAction(nameof(Leave));
    }

    [HttpPost]
    public async Task<IActionResult> CancelLeave(int id)
    {
        var l = await db.LeaveRequests.FirstOrDefaultAsync(x => x.Id == id && x.EmployeeId == Me.Id);
        if (l is null) return NotFound();
        if (l.Status != "pending") { TempData["err"] = "Only applications that are still waiting can be cancelled. Ask the office to change a decided one."; return RedirectToAction(nameof(Leave)); }
        db.LeaveRequests.Remove(l);
        await db.SaveChangesAsync();
        TempData["ok"] = "Leave application cancelled.";
        return RedirectToAction(nameof(Leave));
    }

    // ───────── Salary ─────────

    public async Task<IActionResult> Salary() =>
        View(await db.SalaryPayments.AsNoTracking().Where(s => s.EmployeeId == Me.Id).OrderByDescending(s => s.Month).ToListAsync());

    public async Task<IActionResult> Payslip(int id)
    {
        var p = await db.SalaryPayments.AsNoTracking().Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id && x.EmployeeId == Me.Id);
        if (p is null) return NotFound();
        ViewBag.Address = await Hr.GetAsync(db, Hr.AddressKey);
        ViewBag.Back = "/salary";
        return View("Payslip", p);
    }

    // ───────── Lunch ─────────

    public async Task<IActionResult> Lunch(string? month)
    {
        var m = Hr.ParseMonth(month);
        var end = m.AddMonths(1);
        var leave = await db.LeaveRequests.AsNoTracking().Where(l => l.EmployeeId == Me.Id && l.Status == "approved" && l.From < end && l.To >= m).ToListAsync();
        var days = new HashSet<int>();
        foreach (var l in leave)
            for (var d = l.From < m ? m : l.From; d <= l.To && d < end; d = d.AddDays(1)) days.Add(d.Day);
        return View(new PortalLunchVm
        {
            Month = m,
            Counts = await db.MealEntries.AsNoTracking().Where(x => x.EmployeeId == Me.Id && x.Date >= m && x.Date < end).ToDictionaryAsync(x => x.Date.Day, x => x.Count),
            LeaveDays = days,
            Rate = await Hr.MealRateAsync(db),
            Cutoff = await EmployeeAccounts.LunchCutoffAsync(db),
        });
    }

    /// <summary>Turns lunch on or off for one day (today before the cut-off time, or a future day).</summary>
    [HttpPost]
    public async Task<IActionResult> LunchDay(DateTime date, bool take, string? back)
    {
        var day = date.Date;
        var cutoff = await EmployeeAccounts.LunchCutoffAsync(db);
        if (!Me.LunchEnabled) TempData["err"] = "Office lunch is off for you. Turn it on in Settings first.";
        else if (!EmployeeAccounts.LunchEditable(day, cutoff)) TempData["err"] = day == DateTime.Today ? $"Today's lunch can only be changed before {DateTime.Today.Add(cutoff):h:mm tt}. Please tell the office." : "Past days can't be changed.";
        else if (day > DateTime.Today.AddDays(62)) TempData["err"] = "You can plan lunch up to two months ahead.";
        else
        {
            var row = await db.MealEntries.FirstOrDefaultAsync(x => x.EmployeeId == Me.Id && x.Date == day);
            if (take && row is null) db.MealEntries.Add(new MealEntry { EmployeeId = Me.Id, Date = day, Count = 1 });
            else if (!take && row is not null) db.MealEntries.Remove(row);
            await db.SaveChangesAsync();
            TempData["ok"] = take ? $"Lunch booked for {day:dddd d MMM}." : $"No lunch for you on {day:dddd d MMM}.";
        }
        return Url.IsLocalUrl(back) ? Redirect(back) : RedirectToAction(nameof(Lunch), new { month = Hr.MonthKey(day) });
    }

    // ───────── Tasks ─────────

    /// <summary>My tasks: open ones by status, plus what I finished in the last 30 days.</summary>
    public async Task<IActionResult> Tasks()
    {
        var since = DateTime.UtcNow.AddDays(-30);
        return View(await db.WorkTasks.AsNoTracking()
            .Include(t => t.Checklist).Include(t => t.Attachments).Include(t => t.Comments.Where(c => c.AuthorType != "system")).AsSplitQuery()
            .Where(t => t.EmployeeId == Me.Id && (t.Status != "done" || t.CompletedAt >= since))
            .ToListAsync());
    }

    public async Task<IActionResult> Task(int id)
    {
        var t = await db.WorkTasks.Include(x => x.Employee)
            .Include(x => x.Checklist.OrderBy(c => c.SortOrder))
            .Include(x => x.Comments.OrderBy(c => c.CreatedAt))
            .Include(x => x.Attachments)
            .AsSplitQuery().FirstOrDefaultAsync(x => x.Id == id && x.EmployeeId == Me.Id);
        if (t is null) return NotFound();
        ViewBag.WasNew = t.NewForEmployee;
        t.EmployeeSeenAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        ViewBag.NewTasks = Math.Max(0, (int)ViewBag.NewTasks - (ViewBag.WasNew ? 1 : 0));
        return View(t);
    }

    [HttpPost]
    public async Task<IActionResult> TaskStatus(int id, string status)
    {
        var t = await db.WorkTasks.Include(x => x.Comments).FirstOrDefaultAsync(x => x.Id == id && x.EmployeeId == Me.Id);
        if (t is null) return NotFound();
        if (PortfolioCms.Infrastructure.Tasks.SetStatus(t, status, "employee", Me.FullName))
        {
            await db.SaveChangesAsync();
            TempData["ok"] = status == "review" ? "Sent for review. The office will check it." : $"Moved to {PortfolioCms.Infrastructure.Tasks.StatusName(status)}.";
        }
        return RedirectToAction(nameof(Task), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> TaskComment(int id, string? body)
    {
        var t = await db.WorkTasks.Include(x => x.Comments).FirstOrDefaultAsync(x => x.Id == id && x.EmployeeId == Me.Id);
        if (t is null) return NotFound();
        body = (body ?? "").Trim();
        if (body.Length == 0) TempData["err"] = "Write a comment first.";
        else
        {
            t.Comments.Add(new TaskComment { AuthorType = "employee", AuthorName = Me.FullName, Body = body.Length > 4000 ? body[..4000] : body });
            PortfolioCms.Infrastructure.Tasks.Touch(t, "employee");
            await db.SaveChangesAsync();
        }
        return Redirect($"/task/{id}#comments");
    }

    /// <summary>Ticks or unticks a checklist item on one of my tasks.</summary>
    [HttpPost]
    public async Task<IActionResult> TaskCheck(int id)
    {
        var item = await db.TaskChecklistItems.Include(c => c.Task).FirstOrDefaultAsync(c => c.Id == id && c.Task!.EmployeeId == Me.Id);
        if (item?.Task is null) return NotFound();
        item.IsDone = !item.IsDone;
        PortfolioCms.Infrastructure.Tasks.Touch(item.Task, "employee");
        await db.SaveChangesAsync();
        return Redirect($"/task/{item.WorkTaskId}#checklist");
    }

    // ───────── Task files ─────────

    /// <summary>The CMS's private task-files folder (shared, so files can be downloaded from both apps).</summary>
    string TaskFilesFolder => TaskFiles.Folder(PortalSite.CmsDataRoot(config, env));

    /// <summary>Uploads files to one of my tasks. Every file is checked first; if one is wrong, nothing is saved.</summary>
    [HttpPost, RequestSizeLimit(TaskFiles.MaxRequestBytes), RequestFormLimits(MultipartBodyLengthLimit = TaskFiles.MaxRequestBytes)]
    public async Task<IActionResult> TaskUpload(int id, List<IFormFile> files)
    {
        var t = await db.WorkTasks.Include(x => x.Comments).FirstOrDefaultAsync(x => x.Id == id && x.EmployeeId == Me.Id);
        if (t is null) return NotFound();
        if (files.Count == 0) TempData["err"] = "Choose a file first.";
        else if (files.Count > TaskFiles.MaxFilesPerUpload) TempData["err"] = $"Upload at most {TaskFiles.MaxFilesPerUpload} files at a time.";
        else
        {
            foreach (var f in files)
                if (await TaskFiles.ProblemAsync(f) is string problem) { TempData["err"] = problem; return Redirect($"/task/{id}#files"); }
            foreach (var f in files)
            {
                var a = await TaskFiles.SaveAsync(f, id, TaskFilesFolder, "employee", Me.FullName);
                db.TaskAttachments.Add(a);
                PortfolioCms.Infrastructure.Tasks.Log(t, Me.FullName, $"attached {a.FileName}");
            }
            PortfolioCms.Infrastructure.Tasks.Touch(t, "employee");
            await db.SaveChangesAsync();
            TempData["ok"] = files.Count == 1 ? $"“{Path.GetFileName(files[0].FileName)}” uploaded." : $"{files.Count} files uploaded.";
        }
        return Redirect($"/task/{id}#files");
    }

    /// <summary>Downloads a file from one of my tasks (view=1 shows a photo in the browser).</summary>
    public async Task<IActionResult> TaskFile(int id, bool view = false)
    {
        var a = await db.TaskAttachments.AsNoTracking().Include(x => x.Task).FirstOrDefaultAsync(x => x.Id == id && x.Task!.EmployeeId == Me.Id);
        if (a is null || TaskFiles.PathOf(a, TaskFilesFolder) is not string path) return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        // view=true: photos and PDFs open inside the file viewer (only on this site's own pages); everything else downloads.
        if (view && FilePreview.Mode(a.FileName) is "image" or "pdf")
        {
            Response.Headers["Content-Security-Policy"] = "frame-ancestors 'self'";
            return PhysicalFile(path, a.ContentType);
        }
        return PhysicalFile(path, a.ContentType, a.FileName);
    }

    /// <summary>The file viewer's content for a file on one of my tasks (photo, PDF, or Word / Excel / PowerPoint / text / ZIP as safe HTML).</summary>
    public async Task<IActionResult> TaskPreview(int id)
    {
        var a = await db.TaskAttachments.AsNoTracking().Include(x => x.Task).FirstOrDefaultAsync(x => x.Id == id && x.Task!.EmployeeId == Me.Id);
        if (a is null || TaskFiles.PathOf(a, TaskFilesFolder) is not string path) return NotFound();
        var mode = FilePreview.Mode(a.FileName);
        Response.Headers["Content-Security-Policy"] = "default-src 'none'; style-src 'unsafe-inline'; img-src 'self' data:; frame-src 'self'; frame-ancestors 'self'";
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return View(new FilePreviewVm(a, mode, mode == "html" ? FilePreview.ToHtml(path, a.FileName) : "", $"/taskfile/{a.Id}"));
    }

    /// <summary>Removes a file I uploaded myself (files from the office can only be removed by the office).</summary>
    [HttpPost]
    public async Task<IActionResult> TaskDeleteFile(int id)
    {
        var a = await db.TaskAttachments.Include(x => x.Task).ThenInclude(t => t!.Comments)
            .FirstOrDefaultAsync(x => x.Id == id && x.Task!.EmployeeId == Me.Id);
        if (a?.Task is null) return NotFound();
        if (a.UploadedByType != "employee" || a.UploadedByName != Me.FullName)
        {
            TempData["err"] = "You can only remove files you uploaded yourself.";
            return Redirect($"/task/{a.WorkTaskId}#files");
        }
        db.TaskAttachments.Remove(a);
        PortfolioCms.Infrastructure.Tasks.Log(a.Task, Me.FullName, $"removed {a.FileName}");
        PortfolioCms.Infrastructure.Tasks.Touch(a.Task, "employee");
        await db.SaveChangesAsync();
        TaskFiles.Delete(a, TaskFilesFolder);
        TempData["ok"] = $"“{a.FileName}” removed.";
        return Redirect($"/task/{a.WorkTaskId}#files");
    }

    // ───────── Letters ─────────

    public async Task<IActionResult> Letters() =>
        View(await db.EmployeeLetters.AsNoTracking().Where(l => l.EmployeeId == Me.Id).OrderByDescending(l => l.IssuedOn).ThenByDescending(l => l.Id).ToListAsync());

    public async Task<IActionResult> Letter(int id)
    {
        var l = await db.EmployeeLetters.Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id && x.EmployeeId == Me.Id);
        if (l is null) return NotFound();
        if (l.ReadAt is null) { l.ReadAt = DateTime.UtcNow; await db.SaveChangesAsync(); ViewBag.UnreadLetters = Math.Max(0, (int)ViewBag.UnreadLetters - 1); }
        ViewBag.Address = await Hr.GetAsync(db, Hr.AddressKey);
        return View(l);
    }

    public async Task<IActionResult> LetterPrint(int id)
    {
        var l = await db.EmployeeLetters.AsNoTracking().Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id && x.EmployeeId == Me.Id);
        if (l is null) return NotFound();
        ViewBag.Address = await Hr.GetAsync(db, Hr.AddressKey);
        ViewBag.Back = $"/letter/{id}";
        return View("LetterPrint", l);
    }

    // ───────── Settings ─────────

    public IActionResult Settings() => View(Me);

    [HttpPost]
    public async Task<IActionResult> Password(string? currentPassword, string? newPassword, string? confirmPassword)
    {
        var error = !EmployeeAccounts.Verify(Me, currentPassword ?? "") ? "Your current password is wrong."
            : EmployeeAccounts.PasswordProblem(newPassword, confirmPassword)
            ?? (newPassword == currentPassword ? "Choose a new password that's different from the old one." : null);
        if (error is not null) { TempData["err"] = error; return RedirectToAction(nameof(Settings)); }
        var first = Me.PortalMustChangePassword;
        Me.PortalPasswordHash = EmployeeAccounts.Hash(Me, newPassword!);
        Me.PortalMustChangePassword = false;
        Me.PortalStamp = Guid.NewGuid().ToString("N"); // other devices are logged out
        await db.SaveChangesAsync();
        await SignInAsync(Me);
        TempData["ok"] = first ? "Password set. Welcome to the Employee platform!" : "Password changed. Other devices were logged out.";
        return first ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Settings));
    }

    [HttpPost]
    public async Task<IActionResult> LunchSetting(bool lunch)
    {
        Me.LunchEnabled = lunch;
        Me.SelfUpdatedAt = Me.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        TempData["ok"] = lunch ? "Office lunch turned on. Book your days on the Lunch page." : "Office lunch turned off. You won't be added to the lunch sheet.";
        return RedirectToAction(nameof(Settings));
    }

    [HttpPost]
    public async Task<IActionResult> LogoutEverywhere()
    {
        Me.PortalStamp = Guid.NewGuid().ToString("N");
        await db.SaveChangesAsync();
        await SignInAsync(Me); // stay logged in here only
        TempData["ok"] = "Logged out on every other device.";
        return RedirectToAction(nameof(Settings));
    }
}
