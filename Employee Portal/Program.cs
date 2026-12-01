using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using EmployeePortal.Infrastructure;
using PortfolioCms.Data;

// Employee Portal: where employees log in to see their tasks, salary, leave, lunch and letters.
// It uses the same SQL Server database as the CMS (..\Portfolio CMS), which owns the tables.
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRouting(o => o.LowercaseUrls = true);

builder.Services.AddDbContext<CmsDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Cms")));

builder.Services.AddAuthentication(PortalSite.Scheme)
    .AddCookie(PortalSite.Scheme, o =>
    {
        o.LoginPath = "/login";
        o.LogoutPath = "/logout";
        o.AccessDeniedPath = "/login";
        o.ExpireTimeSpan = TimeSpan.FromDays(14);
        o.SlidingExpiration = true;
        // A different name from the CMS login cookie: browsers share cookies between localhost ports.
        o.Cookie.Name = ".EmployeePortal.Auth";
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;
        // Every request: the employee must still be active with access on, and the password must not have been reset since login.
        o.Events.OnValidatePrincipal = async ctx =>
        {
            var id = int.TryParse(ctx.Principal?.FindFirst(PortalSite.IdClaim)?.Value, out var i) ? i : 0;
            var stamp = ctx.Principal?.FindFirst(PortalSite.StampClaim)?.Value;
            var db = ctx.HttpContext.RequestServices.GetRequiredService<CmsDbContext>();
            if (!await db.Employees.AnyAsync(e => e.Id == id && e.PortalEnabled && e.Status == "active" && e.PortalStamp == stamp))
            {
                ctx.RejectPrincipal();
                await ctx.HttpContext.SignOutAsync(PortalSite.Scheme);
            }
        };
    });

builder.Services.AddAntiforgery(o => o.Cookie.Name = ".EmployeePortal.Antiforgery");

// Every page needs the employee login (except the login page); every form is protected against CSRF.
builder.Services.AddControllersWithViews(o =>
{
    o.Filters.Add(new AuthorizeFilter());
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    o.ModelMetadataDetailsProviders.Add(new KeepEmptyStrings());
    o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(5) }));
});

var app = builder.Build();

// Styles and uploaded photos come from the CMS's wwwroot, so both apps look the same and show the same photos.
var cmsWebRoot = PortalSite.CmsWebRoot(app.Configuration, app.Environment);
if (!Directory.Exists(cmsWebRoot))
    app.Logger.LogWarning("CMS wwwroot not found at {Path}. Set Portal:CmsWebRoot in appsettings.json.", cmsWebRoot);
app.Environment.WebRootFileProvider = PortalSite.WebFiles(app.Environment, cmsWebRoot);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseStaticFiles(new StaticFileOptions { FileProvider = app.Environment.WebRootFileProvider });
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// /, /tasks, /task/5, /profile, /leave, /salary, /lunch, /letters, /settings, /login …
app.MapControllerRoute("default", "{action=Index}/{id?}", new { controller = "Portal" });

app.Run();
