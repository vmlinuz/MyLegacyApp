using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Program.cs - Migrated from Global.asax.cs (Application_Start) to .NET 8 minimal hosting model.
//
// Legacy Global.asax.cs Application_Start() registrations migrated as follows:
//   AreaRegistration.RegisterAllAreas()          -> app.MapAreaControllerRoute() (see endpoint routing below)
//   GlobalConfiguration.Configure(WebApiConfig)  -> builder.Services.AddControllers() + app.MapControllers()
//   FilterConfig.RegisterGlobalFilters()         -> builder.Services.AddControllersWithViews(o => o.Filters.Add<...>())
//   RouteConfig.RegisterRoutes()                 -> app.MapControllerRoute() with conventional routing
//   BundleConfig.RegisterBundles()               -> removed; System.Web.Optimization is not available in .NET 8;
//                                                   static assets (CSS/JS) are served directly via app.UseStaticFiles()

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Service registrations
// ---------------------------------------------------------------------------

// Replaces FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters) and
// GlobalConfiguration.Configure(WebApiConfig.Register).
// AddControllersWithViews covers both MVC controllers (Views) and API controllers;
// the HandleErrorAttribute global filter equivalent in ASP.NET Core is the built-in
// exception-handling middleware (app.UseExceptionHandler) configured below.
builder.Services.AddControllersWithViews(options =>
{
    // HandleErrorAttribute was the only filter registered in FilterConfig.
    // In ASP.NET Core this is replaced by the exception-handler middleware;
    // no custom IActionFilter equivalent is needed here.
});

// Provides metadata for minimal-API/OpenAPI endpoint discovery.
// Equivalent of exposing API endpoint information previously implicit in WebApiConfig.
builder.Services.AddEndpointsApiExplorer();

// ---------------------------------------------------------------------------
// Build the application
// ---------------------------------------------------------------------------
var app = builder.Build();

// ---------------------------------------------------------------------------
// Middleware pipeline  (order matters)
// ---------------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    // Shows detailed exception pages in development; replaces the legacy
    // <compilation debug="true" /> in Web.config.
    app.UseDeveloperExceptionPage();
}
else
{
    // Replaces the HandleErrorAttribute global filter registered in FilterConfig.
    // Routes unhandled exceptions to the /Home/Error action.
    app.UseExceptionHandler("/Home/Error");
}

// Serves static files from wwwroot (CSS, JS, images).
// Replaces BundleConfig.RegisterBundles() — bundling/minification from
// System.Web.Optimization is not available in .NET 8; assets are served directly.
app.UseStaticFiles();

// Enables ASP.NET Core routing; must come before UseAuthorization and UseEndpoints.
app.UseRouting();

// Enables authorization middleware.
app.UseAuthorization();

// ---------------------------------------------------------------------------
// Endpoint / route registrations
// ---------------------------------------------------------------------------

// Replaces AreaRegistration.RegisterAllAreas().
// Register area routes before the default controller route so area-prefixed
// URLs resolve correctly.  Add one MapAreaControllerRoute call per area; if
// no Areas folder is used at runtime this call is a no-op.
app.MapAreaControllerRoute(
    name: "areas",
    areaName: "{area:exists}",
    pattern: "{area}/{controller=Home}/{action=Index}/{id?}");

// Replaces WebApiConfig: config.MapHttpAttributeRoutes() + config.Routes.MapHttpRoute("DefaultApi", ...)
// Attribute-routed API controllers (e.g., WeatherController with [Route("api/weather")])
// are automatically discovered by MapControllers().
app.MapControllers();

// Replaces RouteConfig.RegisterRoutes():
//   routes.IgnoreRoute("{resource}.axd/{*pathInfo}") — .axd handlers do not
//     exist in ASP.NET Core; no ignore-route equivalent is needed.
//   routes.MapRoute("Default", "{controller}/{action}/{id}", ...)
//     -> MapControllerRoute with the same defaults.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ---------------------------------------------------------------------------
// Run
// ---------------------------------------------------------------------------
app.Run();
