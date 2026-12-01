using System.Globalization;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using PortfolioCms.Data;
using PortfolioCms.Models;

namespace PortfolioCms.Infrastructure;

/// <summary>
/// Employee platform (/portal): employees log in with their own cookie ("Employee" scheme), separate from the
/// admin login. Admin pages never accept an employee login, and the portal never accepts the admin login.
/// </summary>
public static class Portal
{
    public const string Scheme = "Employee";
    public const string IdClaim = "emp:id";
    public const string StampClaim = "emp:stamp";
    public const string LunchCutoffKey = "__hr.lunchCutoff";

    static readonly PasswordHasher<Employee> Hasher = new();

    public static string Hash(Employee e, string password) => Hasher.HashPassword(e, password);

    public static bool Verify(Employee e, string password) =>
        e.PortalPasswordHash is { Length: > 0 } h && Hasher.VerifyHashedPassword(e, h, password ?? "") != PasswordVerificationResult.Failed;

    /// <summary>Easy-to-read temporary password (no 0/O, 1/l/I), e.g. "kp7v-3hxq-m9ta".</summary>
    public static string TempPassword()
    {
        const string chars = "abcdefghjkmnpqrstuvwxyz23456789";
        var c = Enumerable.Range(0, 12).Select(_ => chars[RandomNumberGenerator.GetInt32(chars.Length)]).ToArray();
        return $"{new string(c, 0, 4)}-{new string(c, 4, 4)}-{new string(c, 8, 4)}";
    }

    public static string? PasswordProblem(string? pw, string? confirm) =>
        (pw?.Length ?? 0) < 8 ? "The new password needs at least 8 characters."
        : pw != confirm ? "The two new passwords are different." : null;

    /// <summary>Until what time employees may change today's lunch ("11:00" by default).</summary>
    public static async Task<TimeSpan> LunchCutoffAsync(CmsDbContext db) =>
        TimeSpan.TryParseExact(await Hr.GetAsync(db, LunchCutoffKey, "11:00"), @"hh\:mm", CultureInfo.InvariantCulture, out var t) ? t : new TimeSpan(11, 0, 0);

    /// <summary>Can the employee still change lunch for this day? Past days: no. Today: only before the cut-off time.</summary>
    public static bool LunchEditable(DateTime day, TimeSpan cutoff) =>
        day.Date > DateTime.Today || (day.Date == DateTime.Today && DateTime.Now.TimeOfDay < cutoff);

    // Profile photos uploaded by employees.
    public const long MaxPhotoBytes = 5 * 1024 * 1024;
    static readonly Dictionary<string, byte[][]> Signatures = new()
    {
        [".jpg"] = [[0xFF, 0xD8, 0xFF]], [".jpeg"] = [[0xFF, 0xD8, 0xFF]],
        [".png"] = [[0x89, 0x50, 0x4E, 0x47]],
        [".webp"] = [[0x52, 0x49, 0x46, 0x46]],
    };

    /// <summary>Saves a JPG / PNG / WebP photo under /uploads/staff/ (checks the real file type, not just the name).</summary>
    public static async Task<(string? Url, string? Error)> SavePhotoAsync(IFormFile? file, int employeeId, IWebHostEnvironment env)
    {
        if (file is null || file.Length == 0) return (null, "Choose a photo first.");
        if (file.Length > MaxPhotoBytes) return (null, "The photo must be 5 MB or smaller.");
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Signatures.TryGetValue(ext, out var sigs)) return (null, "Use a JPG, PNG or WebP photo.");
        var head = new byte[12];
        await using (var s = file.OpenReadStream()) { _ = await s.ReadAsync(head); }
        if (!sigs.Any(sig => head.AsSpan(0, sig.Length).SequenceEqual(sig)) || (ext == ".webp" && !head.AsSpan(8, 4).SequenceEqual("WEBP"u8)))
            return (null, "That file isn't a real JPG, PNG or WebP image.");
        var folder = Path.Combine(env.WebRootPath, "uploads", "staff");
        Directory.CreateDirectory(folder);
        var name = $"{employeeId}-{Guid.NewGuid():N}{ext}";
        await using (var outStream = File.Create(Path.Combine(folder, name))) await file.CopyToAsync(outStream);
        return ($"/uploads/staff/{name}", null);
    }

    /// <summary>Deletes an old photo, but only one the platform itself saved.</summary>
    public static void DeleteOwnPhoto(string? url, IWebHostEnvironment env)
    {
        if (url is null || !url.StartsWith("/uploads/staff/") || url.Contains("..")) return;
        var path = Path.Combine(env.WebRootPath, "uploads", "staff", Path.GetFileName(url));
        try { if (File.Exists(path)) File.Delete(path); } catch { /* not important */ }
    }
}

/// <summary>Marks the Employee platform controller: it uses the employee login instead of the admin login.</summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class EmployeePortalAttribute : Attribute;

/// <summary>Every admin controller needs the admin login; Employee platform controllers need the employee login.</summary>
public class LoginConvention : IControllerModelConvention
{
    static readonly AuthorizationPolicy EmployeePolicy =
        new AuthorizationPolicyBuilder(Portal.Scheme).RequireAuthenticatedUser().RequireClaim(Portal.IdClaim).Build();

    public void Apply(ControllerModel controller) =>
        controller.Filters.Add(controller.ControllerType.IsDefined(typeof(EmployeePortalAttribute), false)
            ? new AuthorizeFilter(EmployeePolicy)
            : new AuthorizeFilter());
}
