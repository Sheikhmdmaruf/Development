using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using PortfolioCms.Data;

namespace PortfolioCms.Infrastructure;

/// <summary>
/// Colour themes for the CMS itself (Site settings → Color theme).
/// Built-in themes: colours here are only for the swatches and the tab icon; the real colours live in admin.css under [data-palette=…].
/// Custom themes: made from one colour; the dark-mode and light-mode shades are worked out here so text stays readable,
/// and the CSS is written into the page by the layouts (<see cref="Css"/>).
/// Stored in site settings "__cms_palette" (the chosen key) and "__cms_custom_palettes" (JSON). Keys starting with "__" never reach the website.
/// </summary>
public static partial class Palettes
{
    public const string SettingKey = "__cms_palette";
    public const string CustomKey = "__cms_custom_palettes";
    public const string HiddenKey = "__cms_hidden_palettes"; // built-in themes the user deleted (JSON list of keys)
    public const string Default = "lime";
    public const int MaxCustom = 12;

    public record Palette(string Key, string Name, string Dark, string Light, string Deep, bool Custom = false);
    public record CustomTheme(string Key, string Name, string Color);

    public static readonly Palette[] BuiltIn =
    [
        new("lime",   "Lime",   "#B9FF66", "#3F6B0A", "#4D7C0F"),
        new("blue",   "Blue",   "#6EA8FF", "#1D4ED8", "#1D4ED8"),
        new("violet", "Violet", "#B79CFF", "#6D28D9", "#6D28D9"),
        new("rose",   "Rose",   "#FF7AA8", "#BE185D", "#BE185D"),
        new("orange", "Orange", "#FF9A4D", "#C2410C", "#C2410C"),
        new("amber",  "Amber",  "#FFD54A", "#8A5A00", "#B7791F"),
        new("teal",   "Teal",   "#4FE0C8", "#0F766E", "#0F766E"),
    ];

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")] public static partial Regex HexColor();
    [GeneratedRegex("^c-[0-9a-f]{8}$")] private static partial Regex CustomKeyFormat();

    // ── reading / saving ──
    public static List<CustomTheme> LoadCustom(CmsDbContext db)
    {
        var json = db.SiteSettings.Find(CustomKey)?.Value;
        if (string.IsNullOrWhiteSpace(json)) return [];
        try
        {
            return (JsonSerializer.Deserialize<List<CustomTheme>>(json) ?? [])
                .Where(c => CustomKeyFormat().IsMatch(c.Key ?? "") && HexColor().IsMatch(c.Color ?? "") && !string.IsNullOrWhiteSpace(c.Name))
                .ToList();
        }
        catch (JsonException) { return []; }
    }

    public static void SaveCustom(CmsDbContext db, List<CustomTheme> list)
    {
        var s = db.SiteSettings.Find(CustomKey);
        if (s is null) { s = new Models.SiteSetting { Key = CustomKey, Label = "CMS custom colour themes" }; db.SiteSettings.Add(s); }
        s.Value = JsonSerializer.Serialize(list);
    }

    public static HashSet<string> LoadHidden(CmsDbContext db)
    {
        var json = db.SiteSettings.Find(HiddenKey)?.Value;
        if (string.IsNullOrWhiteSpace(json)) return [];
        try { return (JsonSerializer.Deserialize<List<string>>(json) ?? []).Where(k => BuiltIn.Any(b => b.Key == k)).ToHashSet(); }
        catch (JsonException) { return []; }
    }

    public static void SaveHidden(CmsDbContext db, HashSet<string> keys)
    {
        var s = db.SiteSettings.Find(HiddenKey);
        if (s is null) { s = new Models.SiteSetting { Key = HiddenKey, Label = "CMS deleted built-in colour themes" }; db.SiteSettings.Add(s); }
        s.Value = JsonSerializer.Serialize(keys.ToList());
    }

    /// <summary>Everything about the themes in one go: the one in use (falls back to the first theme left), the custom ones, the deleted built-ins.</summary>
    public static (Palette Current, List<CustomTheme> Custom, HashSet<string> Hidden) Load(CmsDbContext db)
    {
        var custom = LoadCustom(db);
        var hidden = LoadHidden(db);
        var visible = Visible(custom, hidden);
        var key = db.SiteSettings.Find(SettingKey)?.Value;
        var current = visible.FirstOrDefault(p => p.Key == key) ?? visible.FirstOrDefault() ?? BuiltIn[0];
        return (current, custom, hidden);
    }

    /// <summary>The themes shown in Site settings: built-in ones that weren't deleted, then the custom ones.</summary>
    public static List<Palette> Visible(IEnumerable<CustomTheme> custom, HashSet<string> hidden) =>
        All(custom).Where(p => !hidden.Contains(p.Key)).ToList();

    public static string NewKey() => "c-" + Convert.ToHexString(Guid.NewGuid().ToByteArray()[..4]).ToLowerInvariant();

    /// <summary>Built-in themes first, then the custom ones.</summary>
    public static List<Palette> All(IEnumerable<CustomTheme> custom) =>
        [.. BuiltIn, .. custom.Select(c => { var (d, l, deep) = Shades(c.Color); return new Palette(c.Key, c.Name, d, l, deep, true); })];

    public static Palette Get(string? key, IEnumerable<CustomTheme> custom) =>
        All(custom).FirstOrDefault(p => p.Key == key) ?? BuiltIn[0];

    /// <summary>CSS for the custom themes (built-in ones are in admin.css).</summary>
    public static string Css(IEnumerable<CustomTheme> custom)
    {
        var sb = new StringBuilder();
        foreach (var c in custom)
        {
            var (dark, light, deep) = Shades(c.Color);
            sb.Append($"[data-palette={c.Key}]{{--accent:{dark};--accent-hover:{Mix(dark, "#FFFFFF", .2)};--grad-a:{dark};--grad-b:{deep}}}");
            sb.Append($"[data-theme=light][data-palette={c.Key}]{{--accent:{light};--accent-hover:{Mix(light, "#000000", .15)}}}");
        }
        return sb.ToString();
    }

    // ── colour maths ──
    /// <summary>From one colour: a shade bright enough for the dark theme (dark text on it), one dark enough for the light theme (white text on it), and a deep shade for gradients.</summary>
    public static (string Dark, string Light, string Deep) Shades(string hex)
    {
        hex = hex.ToUpperInvariant();
        var dark = hex;
        for (var i = 0; i < 20 && Contrast(dark, "#0A0A0A") < 7; i++) dark = Mix(dark, "#FFFFFF", .12);
        var light = hex;
        for (var i = 0; i < 20 && Contrast(light, "#FFFFFF") < 5; i++) light = Mix(light, "#000000", .12);
        return (dark, light, Mix(hex, "#000000", .45));
    }

    static (double R, double G, double B) Rgb(string hex) => (
        int.Parse(hex.AsSpan(1, 2), NumberStyles.HexNumber),
        int.Parse(hex.AsSpan(3, 2), NumberStyles.HexNumber),
        int.Parse(hex.AsSpan(5, 2), NumberStyles.HexNumber));

    static string Mix(string a, string b, double t)
    {
        var (r1, g1, b1) = Rgb(a); var (r2, g2, b2) = Rgb(b);
        static int C(double x, double y, double t) => (int)Math.Round(x + (y - x) * t);
        return $"#{C(r1, r2, t):X2}{C(g1, g2, t):X2}{C(b1, b2, t):X2}";
    }

    static double Luminance(string hex)
    {
        static double L(double c) { c /= 255; return c <= .03928 ? c / 12.92 : Math.Pow((c + .055) / 1.055, 2.4); }
        var (r, g, b) = Rgb(hex);
        return .2126 * L(r) + .7152 * L(g) + .0722 * L(b);
    }

    static double Contrast(string a, string b)
    {
        double x = Luminance(a), y = Luminance(b);
        return (Math.Max(x, y) + .05) / (Math.Min(x, y) + .05);
    }
}
