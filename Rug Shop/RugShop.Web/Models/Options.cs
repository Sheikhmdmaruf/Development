namespace RugShop.Web.Models;

/// <summary>Business details. Edit them once in appsettings.json ("Shop").</summary>
public class ShopOptions
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    /// <summary>Digits only, with country code, e.g. 8801XXXXXXXXX.</summary>
    public string WhatsApp { get; set; } = "";
    public string Messenger { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public string Hours { get; set; } = "";
    public decimal DeliveryInsideDhaka { get; set; }
    public decimal DeliveryOutsideDhaka { get; set; }
    /// <summary>Extra delivery charge for every rug above LargeRugSqFt.</summary>
    public decimal LargeRugSurcharge { get; set; }
    public decimal LargeRugSqFt { get; set; }
    public int ReturnDays { get; set; }
}

/// <summary>Custom rug pricing rules. Edit them in appsettings.json ("CustomRug").</summary>
public class CustomRugOptions
{
    public decimal RatePerSqFt { get; set; }
    public decimal MinBillableSqFt { get; set; }
    public decimal MinSideFt { get; set; }
    public decimal MaxWidthFt { get; set; }
    public decimal MaxLengthFt { get; set; }
    public int AdvancePercent { get; set; }
    public int MakingDaysMin { get; set; }
    public int MakingDaysMax { get; set; }
    public int FreeChanges { get; set; }
    public int MaxUploadMb { get; set; }
    public string Tolerance { get; set; } = "";

    /// <summary>
    /// Server-side price for a custom rug. Call this again at checkout: never trust the browser's price.
    /// Round and irregular shapes are billed as the full rectangle around them.
    /// </summary>
    public decimal PriceFor(decimal widthFt, decimal lengthFt)
    {
        var area = Math.Max(widthFt * lengthFt, MinBillableSqFt);
        return Math.Round(area * RatePerSqFt, 0, MidpointRounding.AwayFromZero);
    }
}
