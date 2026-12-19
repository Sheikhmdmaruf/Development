using Microsoft.Extensions.Options;
using RugShop.Web.Models;

namespace RugShop.Web.Services;

/// <summary>Sample data so the front end runs without a database.</summary>
public class SampleCatalog(IOptions<ShopOptions> shopOptions, IOptions<CustomRugOptions> customOptions) : ICatalog
{
    private readonly ShopOptions _shop = shopOptions.Value;
    private readonly CustomRugOptions _custom = customOptions.Value;

    private static readonly List<Rug> Rugs = Build();

    public List<Rug> Search(ShopFilter f)
    {
        IEnumerable<Rug> q = Rugs;
        if (!string.IsNullOrWhiteSpace(f.Q))
            q = q.Where(r => r.Name.Contains(f.Q.Trim(), StringComparison.OrdinalIgnoreCase));
        if (f.Size != null) q = q.Where(r => r.Sizes.Any(s => s.Group == f.Size));
        if (f.Color != null) q = q.Where(r => r.Colors.Contains(f.Color));
        if (f.Shape != null) q = q.Where(r => r.Shape == f.Shape);
        q = f.Price switch
        {
            "under-8000" => q.Where(r => r.Sizes.Any(s => s.Price < 8000)),
            "8000-15000" => q.Where(r => r.Sizes.Any(s => s.Price is >= 8000 and <= 15000)),
            "over-15000" => q.Where(r => r.Sizes.Any(s => s.Price > 15000)),
            _ => q
        };
        q = f.Sort switch
        {
            "price-asc" => q.OrderBy(r => r.FromPrice),
            "price-desc" => q.OrderByDescending(r => r.FromPrice),
            "name" => q.OrderBy(r => r.Name),
            _ => q
        };
        return q.ToList();
    }

    public List<Rug> Featured(int count) => Rugs.Where(r => r.IsFeatured).Take(count).ToList();

    public Rug? FindBySlug(string slug) =>
        Rugs.FirstOrDefault(r => r.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));

    public List<Rug> Related(Rug rug, int count) => Rugs
        .Where(r => r.Id != rug.Id)
        .OrderByDescending(r => r.Colors.Intersect(rug.Colors).Count())
        .Take(count).ToList();

    public List<string> Colors() => Rugs.SelectMany(r => r.Colors).Distinct().Order().ToList();

    public List<GalleryItem> Gallery() =>
    [
        new("~/img/gallery-1.webp", "Clay pools, living room", "6 ft 6 in × 5 ft 6 in", _custom.PriceFor(6.5m, 5.5m), true),
        new("~/img/gallery-2.webp", "Indigo round, reading corner", "6 ft round", _custom.PriceFor(6, 6), false),
        new("~/img/gallery-3.webp", "Walnut river, bedside", "5 ft × 7 ft", _custom.PriceFor(5, 7), true),
        new("~/img/gallery-4.webp", "Forest stripe, hallway", "2 ft 9 in × 8 ft", _custom.PriceFor(2.75m, 8), false),
        new("~/img/gallery-5.webp", "Blue hills, living room", "5 ft × 7 ft", _custom.PriceFor(5, 7), true),
        new("~/img/gallery-6.webp", "Terracotta moon, study", "6 ft round", _custom.PriceFor(6, 6), false),
    ];

    public List<FaqItem> Faqs() =>
    [
        new("How do I choose the right size?",
            "Measure the space, then leave 8 to 12 inches of bare floor around the rug. In a living room, the front legs of the sofa should rest on it. By a bed, let it reach at least 2 feet past the side you step out of. If no ready size fits, order a custom one.", "Ordering"),
        new("How is a custom rug priced?",
            $"Width × length in feet × ৳{_custom.RatePerSqFt:N0} per square foot. The smallest area we charge for is {_custom.MinBillableSqFt:0.##} sq ft. Round and irregular rugs are charged as the full rectangle around the shape, because the cloth and setup are the same.", "Custom rugs"),
        new("What can I send as a design?",
            $"A JPG, PNG or PDF up to {_custom.MaxUploadMb} MB, or a few sentences about your idea. Please only send images you have the right to use. We can refuse logos and cartoon characters.", "Custom rugs"),
        new("How long does a custom rug take?",
            $"Making takes {_custom.MakingDaysMin} to {_custom.MakingDaysMax} days, counted from the day you approve the design preview. Delivery time is added after that.", "Custom rugs"),
        new("How do I pay?",
            $"Ready rugs can be paid in full online or with cash on delivery. Custom rugs need a {_custom.AdvancePercent}% advance, and the balance is paid after you see a photo of the finished rug.", "Ordering"),
        new("Where do you deliver?",
            $"Across Bangladesh. Delivery is ৳{_shop.DeliveryInsideDhaka:N0} inside Dhaka and ৳{_shop.DeliveryOutsideDhaka:N0} outside, with ৳{_shop.LargeRugSurcharge:N0} extra for each rug larger than {_shop.LargeRugSqFt:0.##} sq ft.", "Delivery"),
        new("Can I return a rug?",
            $"Ready rugs can be returned unused within {_shop.ReturnDays} days. Custom rugs can be returned only if they arrive damaged, in the wrong size, or different from the design you approved.", "Delivery"),
        new("How do I care for a tufted rug?",
            "Vacuum without a beater bar, and turn the rug twice a year so it wears evenly. Blot spills at once with a dry cloth. New wool sheds for the first few weeks; that is normal and stops.", "Care"),
    ];

    public PolicyPage? Policy(string slug) => slug switch
    {
        "delivery" => new("delivery", "Delivery", "What it costs, how long it takes and how to follow your order.",
        [
            new("Charges", [$"Inside Dhaka: ৳{_shop.DeliveryInsideDhaka:N0}. Outside Dhaka: ৳{_shop.DeliveryOutsideDhaka:N0}.", $"Each rug larger than {_shop.LargeRugSqFt:0.##} sq ft adds ৳{_shop.LargeRugSurcharge:N0}, because it travels as an oversized parcel."]),
            new("Time", ["Ready rugs leave our workshop within 2 working days.", $"Custom rugs take {_custom.MakingDaysMin} to {_custom.MakingDaysMax} days to make after you approve the design, plus delivery time."]),
            new("Tracking", ["We save the courier name and tracking number on your order. Use your order number and phone number on the tracking page; no login is needed."]),
        ]),
        "returns" => new("returns", "Returns", "Ready rugs and custom rugs follow different rules.",
        [
            new("Ready rugs", [$"Return an unused rug within {_shop.ReturnDays} days of delivery. Keep the original wrapping if you can."]),
            new("Custom rugs", ["A custom rug is made for one person, so we accept a return only if it is damaged, the wrong size, or different from the design you approved.", $"Handmade rugs vary slightly: {_custom.Tolerance}. A difference inside that range is not a fault."]),
            new("Cancelling a custom order", ["If we cannot make your design, we suggest a change or refund the advance in full."]),
        ]),
        "privacy" => new("privacy", "Privacy", "What we keep, why, and who can see it.",
        [
            new("What we collect", ["Your name, phone number, delivery address and, if you give it, your email. We use them to deliver your order and tell you its status."]),
            new("Your design images", ["Only you and our staff can open the image you upload. We do not show it in the gallery without asking you first."]),
            new("Payment", ["Card and mobile wallet details are handled by the payment gateway. We never see or store them."]),
        ]),
        "terms" => new("terms", "Terms", "The rules for ordering, including custom rugs.",
        [
            new("Prices", ["Prices are in Bangladeshi taka. An order keeps the price it was placed at, even if our rate changes later."]),
            new("Custom rugs", [$"We start after two things: the {_custom.AdvancePercent}% advance and your approval of the design preview. {_custom.FreeChanges} design changes are included.", $"Size and colour can vary slightly because the rug is handmade: {_custom.Tolerance}."]),
            new("Designs and copyright", ["You confirm that you have the right to use any image you send. We can refuse logos, cartoon characters and other protected work."]),
        ]),
        _ => null
    };

    private static List<Rug> Build()
    {
        var sizeId = 0;
        RugSize S(string label, decimal w, decimal l, decimal price, int stock) =>
            new() { Id = ++sizeId, Label = label, WidthFt = w, LengthFt = l, Price = price, Stock = stock };
        List<RugSize> Rect(decimal p, int a, int b, int c) =>
            [S("3 × 4 ft", 3, 4, p, a), S("4 × 6 ft", 4, 6, p * 1.9m, b), S("5 × 7 ft", 5, 7, p * 2.7m, c)];
        List<RugSize> Round(decimal p, int a, int b) =>
            [S("4 ft round", 4, 4, p, a), S("6 ft round", 6, 6, p * 2.1m, b)];

        return
        [
            new() { Id = 1, Slug = "nodi", Name = "Nodi", Material = "New Zealand wool, cotton base", Shape = RugShape.Rectangle, Colors = ["Green", "Cream"], IsFeatured = true, Sizes = Rect(6000, 4, 3, 1),
                Description = "Nodi means river. Five currents of sage, sand and deep green run the length of the rug, each one carved at the edge so you can feel where it turns." },
            new() { Id = 2, Slug = "alpona", Name = "Alpona", Material = "Wool and bamboo silk", Shape = RugShape.Round, Colors = ["Red", "Cream"], IsFeatured = true, Sizes = Round(8500, 2, 2), PileMm = 12,
                Description = "Drawn from the rice-paste patterns painted on courtyards for festivals. Two rings of petals open from a small centre, in brick and turmeric on cream." },
            new() { Id = 3, Slug = "dune", Name = "Dune", Material = "New Zealand wool, cotton base", Shape = RugShape.Rectangle, Colors = ["Brown", "Orange"], IsFeatured = true, Sizes = Rect(6200, 3, 0, 2), PileMm = 16,
                Description = "Four layers of warm earth, from pale sand down to dark clay. The thickest pile we make, and the softest to stand on." },
            new() { Id = 4, Slug = "kantha", Name = "Kantha", Material = "Wool, cotton base", Shape = RugShape.Rectangle, Colors = ["Cream", "Blue"], IsFeatured = true, Sizes = Rect(5800, 5, 4, 3),
                Description = "The running stitch of an old quilt, made large. Broken lines of indigo, rust and sage follow each other inward to the middle." },
            new() { Id = 5, Slug = "shapla", Name = "Shapla", Material = "Wool and bamboo silk", Shape = RugShape.Round, Colors = ["Green", "Pink"], IsFeatured = true, Sizes = Round(9000, 1, 1), PileMm = 14,
                Description = "A water lily seen from above. The petals are tufted in two heights, so the flower sits just above the green around it." },
            new() { Id = 6, Slug = "khilan", Name = "Khilan", Material = "Wool, cotton base", Shape = RugShape.Rectangle, Colors = ["Orange", "Brown"], IsFeatured = true, Sizes = Rect(5900, 6, 2, 2),
                Description = "Khilan is an arch. Terracotta steps down to sage in five quiet bands, with plenty of open ground above." },
            new() { Id = 7, Slug = "haor", Name = "Haor", Material = "New Zealand wool", Shape = RugShape.Organic, Colors = ["Green"], Sizes = [S("5 × 4 ft", 5, 4, 10500, 2), S("7 × 6 ft", 7, 6, 19800, 1)], PileMm = 15,
                Description = "Named after the wetlands of Sylhet. The outline has no straight edge, and the pools inside follow it like a map of shallow water." },
            new() { Id = 8, Slug = "jamdani", Name = "Jamdani", Material = "Wool and bamboo silk", Shape = RugShape.Rectangle, Colors = ["Cream", "Red", "Blue"], Sizes = Rect(7200, 2, 2, 1), PileMm = 11,
                Description = "A diamond lattice borrowed from woven muslin, in ink, madder and old gold. Short, dense pile keeps every line sharp." },
            new() { Id = 9, Slug = "choko", Name = "Choko", Material = "Wool, cotton base", Shape = RugShape.Rectangle, Colors = ["Green", "Cream"], Sizes = Rect(5400, 7, 5, 4),
                Description = "A soft check in olive and cream, with a few squares in clay where you do not expect them." },
            new() { Id = 10, Slug = "borsha", Name = "Borsha", Material = "Wool, cotton base", Shape = RugShape.Rectangle, Colors = ["Blue"], Sizes = Rect(5700, 0, 0, 0),
                Description = "The first hour of the monsoon. Long drops in four blues fall at their own pace, with a little lamplight between them." },
            new() { Id = 11, Slug = "khet", Name = "Khet", Material = "Flat wool, jute base", Shape = RugShape.Runner, Colors = ["Green", "Brown"], Sizes = [S("2 × 6 ft", 2, 6, 6400, 4), S("2 ft 9 in × 8 ft", 2.75m, 8, 10800, 3)], PileMm = 9,
                Description = "A runner for halls and kitchens, striped like fields seen from a train. Low pile, so doors open over it." },
            new() { Id = 12, Slug = "chand", Name = "Chand", Material = "New Zealand wool", Shape = RugShape.Round, Colors = ["Blue", "Cream"], Sizes = Round(8200, 3, 2),
                Description = "Half night, half day, with a moon across the line. One small rust planet keeps it company." },
        ];
    }
}
