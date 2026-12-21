namespace CarRental.Users.Models;

public sealed record UserPreferences(
    string Theme = "Dark",
    bool Animations = true,
    string CatalogLayout = "Grid",
    string DefaultCategory = "All",
    string DefaultSort = "PriceAsc")
{
    public bool IsValid() =>
        Theme is "Dark" or "Light" &&
        CatalogLayout is "Grid" or "List" &&
        DefaultCategory is "All" or "Economic" or "SUV" or "Premium" &&
        DefaultSort is "PriceAsc" or "PriceDesc" or "Name";
}
