using PortfolioCms.Models;

namespace PortfolioCms.Infrastructure;

/// <summary>Shared rules for tasks, used by the CMS (TasksController) and the Employee platform (PortalController).</summary>
public static class Tasks
{
    public static readonly (string Value, string Text)[] Statuses =
        [("todo", "To do"), ("doing", "In progress"), ("review", "Ready for review"), ("done", "Done")];

    public static readonly (string Value, string Text)[] Priorities =
        [("low", "Low"), ("normal", "Normal"), ("high", "High"), ("urgent", "Urgent")];

    public static string StatusName(string s) => Statuses.FirstOrDefault(x => x.Value == s).Text ?? s;
    public static string PriorityName(string p) => Priorities.FirstOrDefault(x => x.Value == p).Text ?? p;
    public static bool IsStatus(string? s) => Statuses.Any(x => x.Value == s);
    public static bool IsPriority(string? p) => Priorities.Any(x => x.Value == p);

    /// <summary>CSS class for the status pill.</summary>
    public static string StatusPill(string s) => s switch { "done" => "ok", "review" => "accent", "doing" => "warn", _ => "" };
    public static string PriorityPill(string p) => p switch { "urgent" => "bad", "high" => "warn", "low" => "", _ => "" };

    /// <summary>Records who changed something, so the other side sees a "new" badge.</summary>
    public static void Touch(WorkTask t, string by)
    {
        t.LastActivityAt = t.UpdatedAt = DateTime.UtcNow;
        t.LastActivityBy = by;
        if (by == "admin") t.AdminSeenAt = t.LastActivityAt; else t.EmployeeSeenAt = t.LastActivityAt;
    }

    /// <summary>Changes the status and writes a history line. Returns false when nothing changed.</summary>
    public static bool SetStatus(WorkTask t, string status, string by, string who)
    {
        if (!IsStatus(status) || t.Status == status) return false;
        var old = t.Status;
        t.Status = status;
        t.CompletedAt = status == "done" ? DateTime.UtcNow : null;
        t.Comments.Add(new TaskComment { AuthorType = "system", AuthorName = who, Body = $"moved this from {StatusName(old)} to {StatusName(status)}" });
        Touch(t, by);
        return true;
    }

    public static void Log(WorkTask t, string who, string text) =>
        t.Comments.Add(new TaskComment { AuthorType = "system", AuthorName = who, Body = text });

    /// <summary>"Due today", "Due tomorrow", "3 days late", "Due 12 Dec".</summary>
    public static string DueText(WorkTask t)
    {
        if (t.DueDate is not DateTime d) return "";
        var days = (d.Date - DateTime.Today).Days;
        if (t.Status == "done") return $"Due {d:d MMM}";
        return days switch
        {
            < -1 => $"{-days} days late",
            -1 => "1 day late",
            0 => "Due today",
            1 => "Due tomorrow",
            _ => $"Due {d:d MMM}",
        };
    }

    /// <summary>Clean list of checklist lines from a textarea (one item per line).</summary>
    public static List<string> Lines(string? text) => (text ?? "")
        .Split('\n').Select(l => l.Trim().TrimStart('-', '*', '•').Trim()).Where(l => l.Length > 0)
        .Select(l => l.Length > 200 ? l[..200] : l).Take(50).ToList();
}

/// <summary>
/// What the task page (status buttons, checklist, files, comments) needs, on either side.
/// In the URL patterns "{id}" is the task id (status, comment, upload) or the item / file id (check, file, delete file).
/// </summary>
public record TaskThreadVm(WorkTask Task, bool IsAdmin, string StatusUrl, string CommentUrl, string CheckUrl,
    string UploadUrl, string FileUrl, string DeleteFileUrl, string PreviewUrl);
