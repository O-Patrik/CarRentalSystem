using System.Text.RegularExpressions;

namespace CarRental.Web.Services;

public sealed class VehicleImageResolver
{
    private readonly IWebHostEnvironment _environment;

    public VehicleImageResolver(
        IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public string Resolve(string brand, string model)
    {
        var name = $"{brand}-{model}"
            .ToLowerInvariant();

        var slug = Regex.Replace(
            name, "[^a-z0-9]+", "-").Trim('-');

        var fileName = $"{slug}.webp";

        var relativePath =
            $"images/vehicles/{fileName}";

        var file = _environment.WebRootFileProvider
            .GetFileInfo(relativePath);

        return file.Exists
            ? $"/{relativePath}"
            : "/images/vehicles/placeholder.svg";
    }
}
