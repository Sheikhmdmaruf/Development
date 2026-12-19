using RugShop.Web.Models;

namespace RugShop.Web.Services;

/// <summary>
/// Everything the pages read. Today it is served by <see cref="SampleCatalog"/>.
/// For the real back end, write an EfCatalog that uses your DbContext and swap one line in Program.cs.
/// </summary>
public interface ICatalog
{
    List<Rug> Search(ShopFilter filter);
    List<Rug> Featured(int count);
    Rug? FindBySlug(string slug);
    List<Rug> Related(Rug rug, int count);
    List<string> Colors();
    List<GalleryItem> Gallery();
    List<FaqItem> Faqs();
    PolicyPage? Policy(string slug);
}
