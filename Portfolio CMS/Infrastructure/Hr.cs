using System.Globalization;
using Microsoft.EntityFrameworkCore;
using PortfolioCms.Data;
using PortfolioCms.Models;

namespace PortfolioCms.Infrastructure;

/// <summary>Shared helpers for the Company section (employees, salary, leave, lunch meals, letters).</summary>
public static class Hr
{
    // Saved in SiteSettings. Keys start with "__" so they never show on Site settings.
    public const string CompanyKey = "__hr.company";
    public const string AddressKey = "__hr.address";
    public const string MealRateKey = "__hr.mealRate";

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Money(decimal v) => "৳" + v.ToString("#,0.##", Inv);
    public static string Num(decimal v) => v.ToString("0.##", Inv);

    /// <summary>"2026-12" → 1 Dec 2026 (falls back to this month).</summary>
    public static DateTime ParseMonth(string? s) =>
        DateTime.TryParseExact(s, "yyyy-MM", Inv, DateTimeStyles.None, out var d) ? d : new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

    public static string MonthKey(DateTime m) => m.ToString("yyyy-MM", Inv);

    public static async Task<string> GetAsync(CmsDbContext db, string key, string fallback = "") =>
        (await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == key))?.Value is { Length: > 0 } v ? v : fallback;

    public static async Task SetAsync(CmsDbContext db, string key, string value, string label)
    {
        var s = await db.SiteSettings.FindAsync(key);
        if (s is null) db.SiteSettings.Add(new SiteSetting { Key = key, Value = value, Label = label });
        else s.Value = value;
    }

    public static async Task<decimal> MealRateAsync(CmsDbContext db) =>
        decimal.TryParse(await GetAsync(db, MealRateKey, "0"), NumberStyles.Number, Inv, out var r) ? r : 0;

    public static async Task<string> CompanyAsync(CmsDbContext db) => await GetAsync(db, CompanyKey, "Our Company");

    // ── lists ──

    public static readonly (string Value, string Text)[] Departments =
        [("Design", "Design"), ("Development", "Development"), ("Marketing", "Marketing"), ("Sales", "Sales"),
         ("Accounts", "Accounts"), ("HR & Admin", "HR & Admin"), ("Support", "Support"), ("Operations", "Operations")];

    public static readonly (string Value, string Text)[] LeaveTypes =
        [("casual", "Casual leave"), ("sick", "Sick leave"), ("annual", "Annual leave"), ("maternity", "Maternity / paternity"), ("unpaid", "Unpaid leave"), ("other", "Other")];

    public static string LeaveName(string t) => LeaveTypes.FirstOrDefault(x => x.Value == t).Text ?? t;

    public static readonly string[] BloodGroups = ["", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"];
    public static IEnumerable<(string, string)> BloodGroupOptions => BloodGroups.Select(b => (b, b == "" ? "Not set" : b));

    public static readonly (string Value, string Text)[] PayMethods = [("Bank", "Bank transfer"), ("bKash", "bKash"), ("Nagad", "Nagad"), ("Cash", "Cash"), ("Cheque", "Cheque")];

    /// <summary>Letter kinds. Tone: good (green), bad (red) or neutral.</summary>
    public static readonly (string Value, string Text, string Tone)[] LetterKinds =
    [
        ("appreciation", "Appreciation", "good"),
        ("congratulation", "Congratulations", "good"),
        ("promotion", "Promotion", "good"),
        ("increment", "Salary increment", "good"),
        ("warning", "Warning", "bad"),
        ("showcause", "Show-cause notice", "bad"),
        ("punishment", "Disciplinary action", "bad"),
        ("notice", "General notice", "neutral"),
        ("other", "Other", "neutral"),
    ];

    public static string LetterName(string k) => LetterKinds.FirstOrDefault(x => x.Value == k).Text ?? k;
    public static string LetterTone(string k) => LetterKinds.FirstOrDefault(x => x.Value == k).Tone ?? "neutral";

    /// <summary>Starting text for each letter kind. {name} etc. are filled in when the letter is saved.</summary>
    public static readonly Dictionary<string, (string Subject, string Body)> Templates = new()
    {
        ["appreciation"] = ("Letter of Appreciation",
            "Dear {name},\n\nOn behalf of {company}, I would like to sincerely thank you for your outstanding work as {designation}. Your dedication, professionalism and positive attitude make a real difference to our team.\n\n[Describe what they did well here.]\n\nWe are proud to have you with us and look forward to your continued success.\n\nWith appreciation,"),
        ["congratulation"] = ("Congratulations",
            "Dear {name},\n\nCongratulations on [the achievement / occasion]! Everyone at {company} is delighted for you.\n\nThis is a well-deserved result of your hard work and commitment. Keep up the great work.\n\nWarm regards,"),
        ["promotion"] = ("Promotion Letter",
            "Dear {name},\n\nWe are pleased to inform you that you have been promoted from {designation} to [new position], effective from [date].\n\nThis promotion reflects your excellent performance and contribution to {company}. Your new monthly salary will be ৳[amount].\n\nCongratulations, and we wish you every success in your new role.\n\nSincerely,"),
        ["increment"] = ("Salary Increment Letter",
            "Dear {name},\n\nIn recognition of your performance, we are happy to inform you that your monthly salary has been increased from ৳{salary} to ৳[new amount], effective from [month].\n\nThank you for your hard work. We look forward to your continued contribution to {company}.\n\nSincerely,"),
        ["warning"] = ("Warning Letter",
            "Dear {name},\n\nThis letter is a formal warning regarding [describe the issue, e.g. repeated late arrival] on [date(s)].\n\nThis behaviour is against company policy and is not acceptable. You are expected to improve immediately. If this happens again, the management may take further disciplinary action.\n\nPlease treat this matter seriously.\n\nRegards,"),
        ["showcause"] = ("Show-Cause Notice",
            "Dear {name},\n\nIt has come to the management's attention that [describe the incident] on [date].\n\nYou are hereby asked to explain in writing, within 3 (three) working days of receiving this notice, why disciplinary action should not be taken against you.\n\nIf no satisfactory reply is received within this time, the management will decide on the matter without further notice.\n\nRegards,"),
        ["punishment"] = ("Notice of Disciplinary Action",
            "Dear {name},\n\nWith reference to [the show-cause notice dated … / the incident on …], and after reviewing your explanation, the management has decided to take the following action:\n\n[e.g. deduction of ৳___ from your salary / suspension from ___ to ___ / final warning]\n\nAny further misconduct may lead to stricter action, including termination of employment.\n\nRegards,"),
        ["notice"] = ("Official Notice", "Dear {name},\n\n[Write the notice here.]\n\nRegards,"),
        ["other"] = ("", "Dear {name},\n\n\n\nRegards,"),
    };

    /// <summary>Replaces {name}, {designation}… with the employee's details.</summary>
    public static string Fill(string text, Employee e, string company, DateTime date) => (text ?? "")
        .Replace("{name}", e.FullName).Replace("{first}", e.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? e.FullName)
        .Replace("{designation}", string.IsNullOrWhiteSpace(e.Designation) ? "a member of our team" : e.Designation)
        .Replace("{department}", e.Department).Replace("{code}", e.Code).Replace("{company}", company)
        .Replace("{salary}", Num(e.BasicSalary)).Replace("{date}", date.ToString("d MMMM yyyy", Inv));

    public static string Initials(string name) =>
        string.Concat(name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(w => char.ToUpperInvariant(w[0])));

    /// <summary>Approved paid-leave days taken in a year (unpaid leave doesn't count).</summary>
    public static int LeaveUsed(IEnumerable<LeaveRequest> leaves, int year) => leaves
        .Where(l => l.Status == "approved" && l.Type != "unpaid")
        .Sum(l =>
        {
            var from = l.From.Date < new DateTime(year, 1, 1) ? new DateTime(year, 1, 1) : l.From.Date;
            var to = l.To.Date > new DateTime(year, 12, 31) ? new DateTime(year, 12, 31) : l.To.Date;
            return to < from ? 0 : (to - from).Days + 1;
        });
}
