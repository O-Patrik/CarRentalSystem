using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using CarRental.Shared.Configuration;

namespace CarRental.Web.Tests.Infrastructure;

public sealed class CarRentalWebFactory
    : WebApplicationFactory<Program>
{
    private readonly string _directory = Path.Combine(
        Path.GetTempPath(),
        "CarRental.Web.Tests",
        Guid.NewGuid().ToString("N"));

    public string DatabasePath =>
        Path.Combine(_directory, "test.db");

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        Directory.CreateDirectory(_directory);

        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Storage:Provider"] = "Sqlite",
                    ["Storage:DatabasePath"] = DatabasePath
                });
        });

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<StorageOptions>();

            services.AddSingleton(new StorageOptions
            {
                Provider = "Sqlite",
                DatabasePath = DatabasePath
            });
        });
    }

    public HttpClient CreateTestClient()
    {
        var client = CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false,
                HandleCookies = true
            });

        var storage = Services
            .GetRequiredService<StorageOptions>();

        if (!string.Equals(
                Path.GetFullPath(storage.DatabasePath),
                Path.GetFullPath(DatabasePath),
                StringComparison.OrdinalIgnoreCase) ||
            !File.Exists(DatabasePath))
        {
            client.Dispose();

            throw new InvalidOperationException(
                "Test database isolation failed.");
        }

        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing && Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
