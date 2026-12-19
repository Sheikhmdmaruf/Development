# Rug Shop

Front end of the rug shop: ASP.NET Core 8 MVC, Razor views, plain CSS and JavaScript. No database yet.

## Run

```
dotnet run --project RugShop.Web --launch-profile http
```

Then open http://localhost:5031

## Change the business details

`RugShop.Web/appsettings.json`

- `Shop`: name, phone, WhatsApp, Messenger, email, address, delivery charges, return days
- `CustomRug`: rate per sq ft, minimum area, largest size, advance %, making days, free changes

## Where things are

| What | Where |
| --- | --- |
| Pages | `Views/` |
| Colours, type, layout | `wwwroot/css/site.css` (tokens at the top) |
| Pictures | `wwwroot/img/` (`rug-`, `room-` and `detail-` + the rug's slug) |
| Sample rugs, FAQ, policies | `Services/SampleCatalog.cs` |
| Cart, checkout, tracking (browser only) | `wwwroot/js/cart.js`, `wwwroot/js/checkout.js` |
| Custom rug calculator | `wwwroot/js/custom-rug.js`, same rule in C#: `CustomRugOptions.PriceFor` |

## Connecting the back end

1. Write `EfCatalog : ICatalog` using your `DbContext`, then swap the `AddSingleton<ICatalog, SampleCatalog>()` line in `Program.cs` for `AddScoped<ICatalog, EfCatalog>()`. The views do not change.
2. Replace `placeOrder()` in `checkout.js` with a POST to `CartController`. Recalculate every price on the server; never trust the browser's total.
3. Custom rug uploads: the file itself is not sent anywhere yet. Post it as `IFormFile`, check type and size again, and store it outside `wwwroot` so only the customer and staff can open it.
4. Order tracking reads demo orders from the browser. Point it at your orders table.
