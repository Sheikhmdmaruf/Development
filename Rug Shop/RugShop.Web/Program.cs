using RugShop.Web.Models;
using RugShop.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRouting(o => o.LowercaseUrls = true);
builder.Services.AddResponseCompression(o => o.EnableForHttps = true);

builder.Services.Configure<ShopOptions>(builder.Configuration.GetSection("Shop"));
builder.Services.Configure<CustomRugOptions>(builder.Configuration.GetSection("CustomRug"));

// Back end later: replace SampleCatalog with your Entity Framework version of ICatalog (AddScoped).
builder.Services.AddSingleton<ICatalog, SampleCatalog>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error/500");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStatusCodePagesWithReExecute("/error/{0}");
app.UseResponseCompression();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

app.Run();
