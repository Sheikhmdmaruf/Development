using System.Globalization;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using PortfolioCms.Data;
using PortfolioCms.Models;

namespace PortfolioCms.Infrastructure;

/// <summary>
/// Rules shared by the CMS and the Employee Portal (a separate app in ..\Employee Portal that links this file):
/// employee passwords, and until when employees may change today's lunch.
/// </summary>
public static class EmployeeAccounts
{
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
}
