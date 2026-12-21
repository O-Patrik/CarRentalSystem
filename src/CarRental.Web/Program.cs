using CarRental.Web.Infrastructure.Security;
using CarRental.Web.Infrastructure.Concurrency;
using CarRental.Web.Services;
using CarRental.Web.Infrastructure.Seeding;
using CarRental.Persistence.Sqlite;
using CarRental.Web.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args.Where(a => a != "--seed-demo").ToArray());

builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(
        new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddWebSecurity();

builder.Services.AddWebBusiness(
    builder.Configuration);

builder.Services.AddScoped<DemoFleetSeeder>();

builder.Services.AddSingleton<VehicleImageResolver>();

builder.Services.AddWebRateLimiting();

builder.Services.AddScoped<
    CarRental.Web.Services.Clients.IAdminClientReader,
    CarRental.Web.Services.Clients.AdminClientReader>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider
        .GetRequiredService<SqliteDatabaseInitializer>();

    initializer.Initialize();

    if (args.Contains("--seed-demo", StringComparer.Ordinal))
    {
        scope.ServiceProvider
            .GetRequiredService<DemoFleetSeeder>()
            .Seed();

        return;
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();
app.UseRateLimiter();

app.UseMiddleware<BusinessConcurrencyMiddleware>();
app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

public partial class Program { }
