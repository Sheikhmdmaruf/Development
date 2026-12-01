using PortfolioCms.Models;

namespace PortfolioCms.Infrastructure;

/// <summary>
/// Files on tasks — shared by the CMS and the Employee Portal (which links this file).
/// Files live privately in the CMS's App_Data/task-files folder (never on the public website) under random names,
/// and are only handed out by the two apps after checking who is asking.
/// </summary>
public static class TaskFiles
{
    public const long MaxBytes = 25L * 1024 * 1024;   // per file
    public const int MaxFilesPerUpload = 10;
    /// <summary>For [RequestSizeLimit]: 10 files × 25 MB plus room for the form.</summary>
    public const long MaxRequestBytes = MaxFilesPerUpload * MaxBytes + 1024 * 1024;

    // Real file starts ("magic numbers"): a renamed .exe or .html is refused even if it is called report.pdf.
    static readonly byte[] Pdf = "%PDF"u8.ToArray();
    static readonly byte[] Ole = [0xD0, 0xCF, 0x11, 0xE0];     // old Office: .doc .xls .ppt
    static readonly byte[] Zip = [0x50, 0x4B, 0x03, 0x04];     // .docx .xlsx .pptx .zip
    static readonly byte[] Jpg = [0xFF, 0xD8, 0xFF];
    static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47];
    static readonly byte[] Gif = "GIF8"u8.ToArray();
    static readonly byte[] Riff = "RIFF"u8.ToArray();

    /// <summary>Allowed file types: extension → (content type, kind shown in the list, accepted file starts; null = plain text).</summary>
    public static readonly Dictionary<string, (string Type, string Kind, byte[][]? Magic)> Allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = ("application/pdf", "pdf", [Pdf]),
        [".doc"] = ("application/msword", "word", [Ole]),
        [".docx"] = ("application/vnd.openxmlformats-officedocument.wordprocessingml.document", "word", [Zip]),
        [".xls"] = ("application/vnd.ms-excel", "excel", [Ole]),
        [".xlsx"] = ("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "excel", [Zip]),
        [".csv"] = ("text/csv", "excel", null),
        [".ppt"] = ("application/vnd.ms-powerpoint", "ppt", [Ole]),
        [".pptx"] = ("application/vnd.openxmlformats-officedocument.presentationml.presentation", "ppt", [Zip]),
        [".jpg"] = ("image/jpeg", "image", [Jpg]),
        [".jpeg"] = ("image/jpeg", "image", [Jpg]),
        [".jfif"] = ("image/jpeg", "image", [Jpg]),
        [".png"] = ("image/png", "image", [Png]),
        [".gif"] = ("image/gif", "image", [Gif]),
        [".webp"] = ("image/webp", "image", [Riff]),
        [".txt"] = ("text/plain", "text", null),
        [".zip"] = ("application/zip", "zip", [Zip]),
    };

    /// <summary>For the file picker's accept="…".</summary>
    public static string Accept => string.Join(",", Allowed.Keys);
    public const string Friendly = "Word, PDF, PowerPoint, Excel / CSV, photos (JPG, PNG, GIF, WebP), TXT and ZIP — up to 25 MB each";

    public static string Folder(string appDataRoot) => Path.Combine(appDataRoot, "task-files");

    public static string Kind(string fileName) =>
        Allowed.TryGetValue(Path.GetExtension(fileName), out var a) ? a.Kind : "file";

    public static bool IsImage(TaskAttachment a) => Kind(a.FileName) == "image";

    public static string Size(long bytes) =>
        bytes >= 1024 * 1024 ? $"{bytes / 1024d / 1024:0.#} MB" : $"{Math.Max(1, (bytes + 1023) / 1024)} KB";

    /// <summary>Checks one uploaded file. Returns a friendly reason when it can't be used.</summary>
    public static async Task<string?> ProblemAsync(IFormFile f)
    {
        var name = Path.GetFileName(f.FileName ?? "");
        if (f.Length == 0) return $"“{name}” is empty.";
        if (f.Length > MaxBytes) return $"“{name}” is {Size(f.Length)} — the limit is 25 MB per file.";
        if (!Allowed.TryGetValue(Path.GetExtension(name), out var a)) return $"“{name}” can't be attached. Use {Friendly}.";
        var head = new byte[512];
        int read;
        await using (var s = f.OpenReadStream()) read = await s.ReadAsync(head);
        return HeadProblem(head, read, a.Type, a.Magic, name);
    }

    static string? HeadProblem(byte[] head, int read, string type, byte[][]? magic, string name)
    {
        var span = head.AsSpan(0, read);
        if (magic is null)
            return span.Contains((byte)0) ? $"“{name}” doesn't look like a text file." : null; // text: no binary bytes
        var ok = false;
        foreach (var m in magic) if (span.StartsWith(m)) { ok = true; break; }
        if (!ok || (type == "image/webp" && (read < 12 || !span[8..12].SequenceEqual("WEBP"u8))))
            return $"“{name}” isn't a real {Path.GetExtension(name).TrimStart('.').ToUpperInvariant()} file.";
        return null;
    }

    /// <summary>Saves the file under a random name and returns the database row (not yet added).</summary>
    public static async Task<TaskAttachment> SaveAsync(IFormFile f, int taskId, string folder, string byType, string byName)
    {
        Directory.CreateDirectory(folder);
        var ext = Path.GetExtension(f.FileName).ToLowerInvariant();
        var stored = $"{Guid.NewGuid():N}{ext}";
        await using (var outStream = File.Create(Path.Combine(folder, stored))) await f.CopyToAsync(outStream);
        var name = Path.GetFileName(f.FileName).Trim();
        if (name.Length > 255) name = name[..(255 - ext.Length)] + ext;
        return new TaskAttachment
        {
            WorkTaskId = taskId, FileName = name, StoredName = stored, ContentType = Allowed[ext].Type,
            Size = f.Length, UploadedByType = byType, UploadedByName = byName,
        };
    }

    /// <summary>Full path on disk, or null if the stored name looks wrong or the file is missing.</summary>
    public static string? PathOf(TaskAttachment a, string folder)
    {
        if (a.StoredName.Contains('/') || a.StoredName.Contains('\\') || a.StoredName.Contains("..")) return null;
        var p = Path.Combine(folder, a.StoredName);
        return File.Exists(p) ? p : null;
    }

    public static void Delete(TaskAttachment a, string folder)
    {
        try { if (PathOf(a, folder) is string p) File.Delete(p); } catch { /* the database row is what matters */ }
    }
}
