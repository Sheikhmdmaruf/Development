using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioCms.Data;
using PortfolioCms.Infrastructure;
using PortfolioCms.Models;

namespace PortfolioCms.Controllers;

public class TaskListVm
{
    public List<WorkTask> Tasks { get; set; } = [];
    public List<Employee> Employees { get; set; } = [];
    public List<string> Labels { get; set; } = [];
    public string View { get; set; } = "board";
    public int? Employee { get; set; }
    public string? Priority { get; set; }
    public string? Label { get; set; }
    public string? Q { get; set; }
    public bool ShowDone { get; set; }
    public int Open { get; set; }
    public int Overdue { get; set; }
    public int Review { get; set; }
    public int DoneThisWeek { get; set; }
}

public class TaskFormVm
{
    public WorkTask Task { get; set; } = new();
    public string ChecklistText { get; set; } = "";
    public List<Employee> Employees { get; set; } = [];
}

/// <summary>Company → Tasks: give work to employees, follow it on a board, talk about it in comments.</summary>
public class TasksController(CmsDbContext db, IWebHostEnvironment env) : Controller
{
    /// <summary>History lines by the admin are stored as "Office"; the admin sees them as "You".</summary>
    const string Me = "Office";

    public async Task<IActionResult> Index(string? view, int? employee, string? priority, string? label, string? q, bool done = false)
    {
        var all = db.WorkTasks.AsNoTracking();
        var query = all.Include(t => t.Employee).Include(t => t.Checklist).Include(t => t.Attachments).Include(t => t.Comments.Where(c => c.AuthorType != "system")).AsSplitQuery();
        if (employee is int e) query = e == 0 ? query.Where(t => t.EmployeeId == null) : query.Where(t => t.EmployeeId == e);
        if (Tasks.IsPriority(priority)) query = query.Where(t => t.Priority == priority);
        if (!string.IsNullOrWhiteSpace(label)) query = query.Where(t => t.Label == label);
        if (!string.IsNullOrWhiteSpace(q)) { q = q.Trim(); query = query.Where(t => t.Title.Contains(q) || t.Description.Contains(q) || t.Label.Contains(q)); }
        // The board always shows recently finished work; the list hides done tasks unless asked.
        var weekAgo = DateTime.UtcNow.AddDays(-7);
        var isList = view == "list";
        if (isList && !done) query = query.Where(t => t.Status != "done");
        if (!isList) query = query.Where(t => t.Status != "done" || t.CompletedAt >= weekAgo.AddDays(-23));

        var today = DateTime.Today;
        return View(new TaskListVm
        {
            Tasks = await query.ToListAsync(),
            Employees = await db.Employees.AsNoTracking().Where(x => x.Status == "active").OrderBy(x => x.FullName).ToListAsync(),
            Labels = await all.Where(t => t.Label != "").Select(t => t.Label).Distinct().OrderBy(l => l).ToListAsync(),
            View = isList ? "list" : "board",
            Employee = employee, Priority = priority, Label = label, Q = q, ShowDone = done,
            Open = await all.CountAsync(t => t.Status != "done"),
            Overdue = await all.CountAsync(t => t.Status != "done" && t.DueDate < today),
            Review = await all.CountAsync(t => t.Status == "review"),
            DoneThisWeek = await all.CountAsync(t => t.Status == "done" && t.CompletedAt >= weekAgo),
        });
    }

    public async Task<IActionResult> Create(int? employeeId, string? status)
    {
        var t = new WorkTask { EmployeeId = employeeId, Status = Tasks.IsStatus(status) ? status! : "todo", DueDate = DateTime.Today.AddDays(7) };
        return View("Edit", new TaskFormVm { Task = t, Employees = await Assignable(null) });
    }

    [HttpPost]
    public async Task<IActionResult> Create([Bind(Prefix = "Task")] WorkTask model, string? checklistText)
    {
        await ValidateAsync(model);
        if (!ModelState.IsValid) return View("Edit", new TaskFormVm { Task = model, ChecklistText = checklistText ?? "", Employees = await Assignable(model.EmployeeId) });
        var t = new WorkTask
        {
            Title = model.Title.Trim(), Description = model.Description.Trim(), EmployeeId = model.EmployeeId,
            Status = model.Status, Priority = model.Priority, DueDate = model.DueDate?.Date, Label = model.Label.Trim(),
            CompletedAt = model.Status == "done" ? DateTime.UtcNow : null,
        };
        var i = 0;
        foreach (var line in Tasks.Lines(checklistText)) t.Checklist.Add(new TaskChecklistItem { Text = line, SortOrder = i++ });
        Tasks.Log(t, Me, "created this task");
        Tasks.Touch(t, "admin");
        db.WorkTasks.Add(t);
        await db.SaveChangesAsync();
        TempData["ok"] = $"Task “{t.Title}” created.";
        return RedirectToAction(nameof(Details), new { id = t.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var t = await db.WorkTasks.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return t is null ? NotFound() : View(new TaskFormVm { Task = t, Employees = await Assignable(t.EmployeeId) });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "Task")] WorkTask model)
    {
        model.Id = id;
        await ValidateAsync(model);
        var t = await db.WorkTasks.Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();
        if (!ModelState.IsValid) return View(new TaskFormVm { Task = model, Employees = await Assignable(model.EmployeeId) });

        if (t.EmployeeId != model.EmployeeId)
        {
            var name = model.EmployeeId is int eid ? (await db.Employees.FindAsync(eid))?.FullName : null;
            Tasks.Log(t, Me, name is null ? "removed the assignee" : $"assigned this to {name}");
            t.EmployeeSeenAt = null; // the new person sees it as new
        }
        if (t.DueDate?.Date != model.DueDate?.Date) Tasks.Log(t, Me, model.DueDate is DateTime d ? $"changed the due date to {d:d MMM yyyy}" : "removed the due date");
        if (t.Priority != model.Priority) Tasks.Log(t, Me, $"changed priority to {Tasks.PriorityName(model.Priority)}");
        Tasks.SetStatus(t, model.Status, "admin", Me);
        (t.Title, t.Description, t.EmployeeId, t.Priority, t.DueDate, t.Label) =
            (model.Title.Trim(), model.Description.Trim(), model.EmployeeId, model.Priority, model.DueDate?.Date, model.Label.Trim());
        Tasks.Touch(t, "admin");
        await db.SaveChangesAsync();
        TempData["ok"] = $"Task “{t.Title}” saved.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var t = await db.WorkTasks.Include(x => x.Employee)
            .Include(x => x.Checklist.OrderBy(c => c.SortOrder))
            .Include(x => x.Comments.OrderBy(c => c.CreatedAt))
            .Include(x => x.Attachments)
            .AsSplitQuery().FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();
        ViewBag.WasNew = t.NewForAdmin;
        t.AdminSeenAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return View(t);
    }

    /// <summary>Changes the status (buttons on the task page, or dragging a card on the board → JSON).</summary>
    [HttpPost]
    public async Task<IActionResult> Status(int id, string status)
    {
        var t = await db.WorkTasks.Include(x => x.Comments).FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();
        var changed = Tasks.SetStatus(t, status, "admin", Me);
        await db.SaveChangesAsync();
        if (Request.Headers.Accept.ToString().Contains("application/json"))
            return Json(new { status = t.Status, message = changed ? $"“{t.Title}” moved to {Tasks.StatusName(t.Status)}." : "" });
        if (changed) TempData["ok"] = $"Moved to {Tasks.StatusName(t.Status)}.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Comment(int id, string? body)
    {
        var t = await db.WorkTasks.Include(x => x.Comments).FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();
        body = (body ?? "").Trim();
        if (body.Length == 0) TempData["err"] = "Write a comment first.";
        else
        {
            t.Comments.Add(new TaskComment { AuthorType = "admin", AuthorName = User.Identity?.Name ?? "Admin", Body = body.Length > 4000 ? body[..4000] : body });
            Tasks.Touch(t, "admin");
            await db.SaveChangesAsync();
        }
        return Redirect($"/tasks/details/{id}#comments");
    }

    [HttpPost]
    public async Task<IActionResult> Check(int id)
    {
        var item = await db.TaskChecklistItems.Include(c => c.Task).FirstOrDefaultAsync(c => c.Id == id);
        if (item?.Task is null) return NotFound();
        item.IsDone = !item.IsDone;
        Tasks.Touch(item.Task, "admin");
        await db.SaveChangesAsync();
        return Redirect($"/tasks/details/{item.WorkTaskId}#checklist");
    }

    [HttpPost]
    public async Task<IActionResult> AddCheck(int id, string? text)
    {
        var t = await db.WorkTasks.Include(x => x.Checklist).FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();
        var lines = Tasks.Lines(text);
        var next = t.Checklist.Count == 0 ? 0 : t.Checklist.Max(c => c.SortOrder) + 1;
        foreach (var l in lines) t.Checklist.Add(new TaskChecklistItem { Text = l, SortOrder = next++ });
        if (lines.Count > 0) { Tasks.Touch(t, "admin"); await db.SaveChangesAsync(); }
        return Redirect($"/tasks/details/{id}#checklist");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCheck(int id)
    {
        var item = await db.TaskChecklistItems.FindAsync(id);
        if (item is null) return NotFound();
        db.TaskChecklistItems.Remove(item);
        await db.SaveChangesAsync();
        return Redirect($"/tasks/details/{item.WorkTaskId}#checklist");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await db.WorkTasks.Include(x => x.Attachments).FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();
        var files = t.Attachments.ToList();
        db.WorkTasks.Remove(t);
        await db.SaveChangesAsync();
        foreach (var a in files) TaskFiles.Delete(a, FilesFolder);
        TempData["ok"] = $"Task “{t.Title}” deleted.";
        return RedirectToAction(nameof(Index));
    }

    // ───────── Files ─────────

    /// <summary>Private folder for task files: App_Data/task-files (shared with the Employee Portal).</summary>
    string FilesFolder => TaskFiles.Folder(Path.Combine(env.ContentRootPath, "App_Data"));

    /// <summary>Uploads one or more files to a task. Each file is checked (type, real content, 25 MB) before anything is saved.</summary>
    [HttpPost, RequestSizeLimit(TaskFiles.MaxRequestBytes), RequestFormLimits(MultipartBodyLengthLimit = TaskFiles.MaxRequestBytes)]
    public async Task<IActionResult> Upload(int id, List<IFormFile> files)
    {
        var t = await db.WorkTasks.Include(x => x.Comments).FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();
        if (files.Count == 0) TempData["err"] = "Choose a file first.";
        else if (files.Count > TaskFiles.MaxFilesPerUpload) TempData["err"] = $"Upload at most {TaskFiles.MaxFilesPerUpload} files at a time.";
        else
        {
            foreach (var f in files)
                if (await TaskFiles.ProblemAsync(f) is string problem) { TempData["err"] = problem; return Redirect($"/tasks/details/{id}#files"); }
            foreach (var f in files)
            {
                var a = await TaskFiles.SaveAsync(f, id, FilesFolder, "admin", User.Identity?.Name ?? "Admin");
                db.TaskAttachments.Add(a);
                Tasks.Log(t, Me, $"attached {a.FileName}");
            }
            Tasks.Touch(t, "admin");
            await db.SaveChangesAsync();
            TempData["ok"] = files.Count == 1 ? $"“{Path.GetFileName(files[0].FileName)}” uploaded." : $"{files.Count} files uploaded.";
        }
        return Redirect($"/tasks/details/{id}#files");
    }

    /// <summary>Downloads a file (view=1 shows a photo in the browser instead).</summary>
    [HttpGet("/tasks/file/{id:int}")]
    public async Task<IActionResult> Download(int id, bool view = false)
    {
        var a = await db.TaskAttachments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (a is null || TaskFiles.PathOf(a, FilesFolder) is not string path) return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        // view=true: photos and PDFs open inside the file viewer (only on this site's own pages); everything else downloads.
        if (view && FilePreview.Mode(a.FileName) is "image" or "pdf")
        {
            Response.Headers["Content-Security-Policy"] = "frame-ancestors 'self'";
            return PhysicalFile(path, a.ContentType);
        }
        return PhysicalFile(path, a.ContentType, a.FileName);
    }

    /// <summary>The file viewer's content: photo, PDF, or Word / Excel / PowerPoint / text / ZIP turned into safe HTML.</summary>
    [HttpGet("/tasks/preview/{id:int}")]
    public async Task<IActionResult> Preview(int id)
    {
        var a = await db.TaskAttachments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (a is null || TaskFiles.PathOf(a, FilesFolder) is not string path) return NotFound();
        var mode = FilePreview.Mode(a.FileName);
        // No scripts at all; pictures only from this site or inside the page; only frames from this site.
        Response.Headers["Content-Security-Policy"] = "default-src 'none'; style-src 'unsafe-inline'; img-src 'self' data:; frame-src 'self'; frame-ancestors 'self'";
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return View(new FilePreviewVm(a, mode, mode == "html" ? FilePreview.ToHtml(path, a.FileName) : "", $"/tasks/file/{a.Id}"));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteFile(int id)
    {
        var a = await db.TaskAttachments.Include(x => x.Task).ThenInclude(t => t!.Comments).FirstOrDefaultAsync(x => x.Id == id);
        if (a?.Task is null) return NotFound();
        db.TaskAttachments.Remove(a);
        Tasks.Log(a.Task, Me, $"removed {a.FileName}");
        Tasks.Touch(a.Task, "admin");
        await db.SaveChangesAsync();
        TaskFiles.Delete(a, FilesFolder);
        TempData["ok"] = $"“{a.FileName}” removed.";
        return Redirect($"/tasks/details/{a.WorkTaskId}#files");
    }

    async Task ValidateAsync(WorkTask m)
    {
        m.Title = (m.Title ?? "").Trim();
        if (m.Title.Length == 0) ModelState.AddModelError("Task.Title", "Give the task a title.");
        if (!Tasks.IsStatus(m.Status)) m.Status = "todo";
        if (!Tasks.IsPriority(m.Priority)) m.Priority = "normal";
        if (m.EmployeeId is int eid && !await db.Employees.AnyAsync(e => e.Id == eid)) m.EmployeeId = null;
    }

    /// <summary>Active employees, plus the current assignee even if they have left.</summary>
    Task<List<Employee>> Assignable(int? current) => db.Employees.AsNoTracking()
        .Where(e => e.Status == "active" || e.Id == current).OrderBy(e => e.FullName).ToListAsync();
}
