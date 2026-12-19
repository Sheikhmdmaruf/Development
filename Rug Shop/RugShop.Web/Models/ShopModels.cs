namespace RugShop.Web.Models;

public enum RugShape { Rectangle, Round, Runner, Organic }

/// <summary>One ready-made ("common") rug design. Each size carries its own price and stock.</summary>
public class Rug
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string Material { get; set; } = "";
    public string Description { get; set; } = "";
    public RugShape Shape { get; set; }
    public int PileMm { get; set; } = 14;

    /// <summary>Colour families used by the shop filter, e.g. "Green".</summary>
    public List<string> Colors { get; set; } = [];
    public List<RugSize> Sizes { get; set; } = [];
    public bool IsFeatured { get; set; }

    public string MainImage => $"~/img/rug-{Slug}.webp";
    public string RoomImage => $"~/img/room-{Slug}.webp";
    public string DetailImage => $"~/img/detail-{Slug}.webp";

    public decimal FromPrice => Sizes.Min(s => s.Price);
    public bool IsSoldOut => Sizes.All(s => s.Stock <= 0);
}

public class RugSize
{
    public int Id { get; set; }
    public string Label { get; set; } = "";
    public decimal WidthFt { get; set; }
    public decimal LengthFt { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }

    /// <summary>Small up to 15 sq ft, Medium up to 30, Large above.</summary>
    public string Group => (WidthFt * LengthFt) switch { <= 15 => "Small", <= 30 => "Medium", _ => "Large" };
}

public record GalleryItem(string Image, string Title, string Size, decimal Price, bool Wide);

public record FaqItem(string Question, string Answer, string Topic);

public record PolicyPage(string Slug, string Title, string Intro, List<PolicySection> Sections);

public record PolicySection(string Heading, List<string> Paragraphs);
