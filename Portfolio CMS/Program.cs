using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using PortfolioCms.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRouting(o => o.LowercaseUrls = true);

builder.Services.AddDbContext<CmsDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Cms")));

// Encrypts the saved SMTP password (keys are kept in your Windows user profile).
builder.Services.AddDataProtection().SetApplicationName("PortfolioCms");
builder.Services.AddScoped<PortfolioCms.Infrastructure.Mailer>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/account/login";
        o.LogoutPath = "/account/logout";
        o.ExpireTimeSpan = TimeSpan.FromDays(7);
        o.SlidingExpiration = true;
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;
    })
    // Employee platform (/portal): its own login cookie. Admin pages never read it (see LoginConvention).
    .AddCookie(PortfolioCms.Infrastructure.Portal.Scheme, o =>
    {
        o.LoginPath = "/portal/login";
        o.LogoutPath = "/portal/logout";
        o.AccessDeniedPath = "/portal/login";
        o.ExpireTimeSpan = TimeSpan.FromDays(14);
        o.SlidingExpiration = true;
        o.Cookie.Name = ".PortfolioCms.Employee";
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;
        // Each request: the employee must still be active with access on, and the password must not have been reset since login.
        o.Events.OnValidatePrincipal = async ctx =>
        {
            var id = int.TryParse(ctx.Principal?.FindFirst(PortfolioCms.Infrastructure.Portal.IdClaim)?.Value, out var i) ? i : 0;
            var stamp = ctx.Principal?.FindFirst(PortfolioCms.Infrastructure.Portal.StampClaim)?.Value;
            var db = ctx.HttpContext.RequestServices.GetRequiredService<CmsDbContext>();
            var ok = await db.Employees.AnyAsync(e => e.Id == id && e.PortalEnabled && e.Status == "active" && e.PortalStamp == stamp);
            if (!ok)
            {
                ctx.RejectPrincipal();
                await ctx.HttpContext.SignOutAsync(PortfolioCms.Infrastructure.Portal.Scheme);
            }
        };
    });

// Every dashboard page needs the admin login (Employee platform pages need the employee login);
// every form is protected against CSRF.
builder.Services.AddControllersWithViews(o =>
{
    o.Conventions.Add(new PortfolioCms.Infrastructure.LoginConvention());
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    o.ModelMetadataDetailsProviders.Add(new KeepEmptyStrings());
    o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
}).AddJsonOptions(o => o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull);

// The website (e.g. http://localhost:5173) may call the public API.
var origins = builder.Configuration.GetSection("Cms:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy("site", p => p.WithOrigins(origins).AllowAnyHeader().WithMethods("GET", "POST")));

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("submissions", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(10) }));
    o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(5) }));
});

var app = builder.Build();

// Create / update the SQL Server database and load the starting content.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CmsDbContext>();
    await db.Database.MigrateAsync();
    await Seeder.RunAsync(db, app.Environment.ContentRootPath);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/home/error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

app.Run();
