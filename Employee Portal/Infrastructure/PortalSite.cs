using Microsoft.Extensions.FileProviders;

namespace EmployeePortal.Infrastructure;

/// <summary>Login cookie names, and the files this portal shares with the CMS (styles and uploaded photos).</summary>
public static class PortalSite
{
    public const string Scheme = "Employee";
    public const string IdClaim = "emp:id";
    public const string StampClaim = "emp:stamp";

    /// <summary>
    /// The CMS's wwwroot folder (setting "Portal:CmsWebRoot"). The portal serves the CMS's styles from it, and saves
    /// employee photos into its uploads folder, so a photo uploaded here also shows in the CMS (same /uploads/… address).
    /// </summary>
    public static string CmsWebRoot(IConfiguration config, IWebHostEnvironment env) =>
        Path.GetFullPath(Path.Combine(env.ContentRootPath, config["Portal:CmsWebRoot"] ?? "../Portfolio CMS/wwwroot"));

    /// <summary>
    /// The CMS's private App_Data folder (setting "Portal:CmsDataRoot"). Task files live in its task-files folder,
    /// so files uploaded in either app can be downloaded from both. It is never served as a public folder.
    /// </summary>
    public static string CmsDataRoot(IConfiguration config, IWebHostEnvironment env) =>
        Path.GetFullPath(Path.Combine(env.ContentRootPath, config["Portal:CmsDataRoot"] ?? "../Portfolio CMS/App_Data"));

    /// <summary>Portal files first, then the CMS's (css/admin.css, css/hr.css, js/admin.js, uploads/…).</summary>
    public static IFileProvider WebFiles(IWebHostEnvironment env, string cmsWebRoot) =>
        Directory.Exists(cmsWebRoot)
            ? new CompositeFileProvider(env.WebRootFileProvider, new PhysicalFileProvider(cmsWebRoot))
            : env.WebRootFileProvider;

    // ── Profile photos ──
    public const long MaxPhotoBytes = 15 * 1024 * 1024; // the browser normally shrinks photos to ~100 KB first (js/photo.js)
    static readonly Dictionary<string, byte[][]> Signatures = new()
    {
        [".jpg"] = [[0xFF, 0xD8, 0xFF]], [".jpeg"] = [[0xFF, 0xD8, 0xFF]], [".jfif"] = [[0xFF, 0xD8, 0xFF]],
        [".png"] = [[0x89, 0x50, 0x4E, 0x47]],
        [".webp"] = [[0x52, 0x49, 0x46, 0x46]],
    };

    /// <summary>Saves a JPG / PNG / WebP photo under {CMS wwwroot}/uploads/staff/ (checks the real file type, not just the name).</summary>
    public static async Task<(string? Url, string? Error)> SavePhotoAsync(IFormFile? file, int employeeId, string cmsWebRoot)
    {
        if (file is null || file.Length == 0) return (null, "Choose a photo first.");
        if (file.Length > MaxPhotoBytes) return (null, "The photo must be 15 MB or smaller.");
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Signatures.TryGetValue(ext, out var sigs)) return (null, "Use a JPG, PNG or WebP photo.");
        var head = new byte[12];
        await using (var s = file.OpenReadStream()) { _ = await s.ReadAsync(head); }
        if (!sigs.Any(sig => head.AsSpan(0, sig.Length).SequenceEqual(sig)) || (ext == ".webp" && !head.AsSpan(8, 4).SequenceEqual("WEBP"u8)))
            return (null, "That file isn't a real JPG, PNG or WebP image.");
        var folder = Path.Combine(cmsWebRoot, "uploads", "staff");
        Directory.CreateDirectory(folder);
        var name = $"{employeeId}-{Guid.NewGuid():N}{(ext == ".jfif" ? ".jpg" : ext)}";
        await using (var outStream = File.Create(Path.Combine(folder, name))) await file.CopyToAsync(outStream);
        return ($"/uploads/staff/{name}", null);
    }

    /// <summary>Deletes an old photo, but only one the portal itself saved.</summary>
    public static void DeleteOwnPhoto(string? url, string cmsWebRoot)
    {
        if (url is null || !url.StartsWith("/uploads/staff/") || url.Contains("..")) return;
        var path = Path.Combine(cmsWebRoot, "uploads", "staff", Path.GetFileName(url));
        try { if (File.Exists(path)) File.Delete(path); } catch { /* not important */ }
    }
}
