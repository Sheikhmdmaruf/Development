namespace RugShop.Web.Models;

public class HomeViewModel
{
    public List<Rug> Featured { get; set; } = [];
    public List<FaqItem> Faqs { get; set; } = [];
    public List<GalleryItem> Gallery { get; set; } = [];
}

/// <summary>Bound from the query string, so every filter is a shareable link.</summary>
public class ShopFilter
{
    public string? Q { get; set; }
    public string? Size { get; set; }
    public string? Color { get; set; }
    public RugShape? Shape { get; set; }
    public string? Price { get; set; }
    public string? Sort { get; set; }

    public bool HasAny => !string.IsNullOrWhiteSpace(Q) || Size != null || Color != null || Shape != null || Price != null;
}

public class ShopViewModel
{
    public ShopFilter Filter { get; set; } = new();
    public List<Rug> Rugs { get; set; } = [];
    public List<string> Colors { get; set; } = [];
}

public class RugDetailsViewModel
{
    public Rug Rug { get; set; } = new();
    public List<Rug> Related { get; set; } = [];
}
