namespace CarRental.Shared.Configuration;

public sealed class StorageOptions
{
    public string Provider { get; init; } = "Json";

    public string JsonDirectory { get; init; } = "data";

    public string DatabasePath { get; init; }
        = "data/carrental.db";
}
