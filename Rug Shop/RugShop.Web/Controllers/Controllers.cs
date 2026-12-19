using Microsoft.AspNetCore.Mvc;
using RugShop.Web.Models;
using RugShop.Web.Services;

namespace RugShop.Web.Controllers;

public class HomeController(ICatalog catalog) : Controller
{
    public IActionResult Index() => View(new HomeViewModel
    {
        Featured = catalog.Featured(6),
        Faqs = catalog.Faqs().Take(6).ToList(),
        Gallery = catalog.Gallery()
    });

    [Route("gallery")] public IActionResult Gallery() => View(catalog.Gallery());
    [Route("about")] public IActionResult About() => View();
    [Route("contact")] public IActionResult Contact() => View();
    [Route("faq")] public IActionResult Faq() => View(catalog.Faqs());

    [Route("policies/{slug}")]
    public IActionResult Policy(string slug) =>
        catalog.Policy(slug) is { } page ? View(page) : NotFound();

    [Route("error/{code:int?}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int code = 500) => View(code);
}

[Route("rugs")]
public class RugsController(ICatalog catalog) : Controller
{
    [HttpGet("")]
    public IActionResult Index(ShopFilter filter) => View(new ShopViewModel
    {
        Filter = filter,
        Rugs = catalog.Search(filter),
        Colors = catalog.Colors()
    });

    [HttpGet("{slug}")]
    public IActionResult Details(string slug) =>
        catalog.FindBySlug(slug) is { } rug
            ? View(new RugDetailsViewModel { Rug = rug, Related = catalog.Related(rug, 3) })
            : NotFound();
}

public class CustomRugController : Controller
{
    [HttpGet("custom-rug")] public IActionResult Index() => View();
}

/// <summary>
/// Front end only: the cart and demo orders live in the visitor's browser (wwwroot/js/cart.js).
/// Your back end adds the POST actions here and recalculates every price on the server.
/// </summary>
public class CartController : Controller
{
    [HttpGet("cart")] public IActionResult Index() => View();
    [HttpGet("checkout")] public IActionResult Checkout() => View();
    [HttpGet("order-placed")] public IActionResult Placed() => View();
    [HttpGet("track-order")] public IActionResult Track() => View();
}
