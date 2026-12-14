namespace CarRental.App.Models;

public sealed record StartupModel(
    string ApplicationName,
    string Version,
    string StorageProvider,
    string DataDirectory,
    int MinRentalDays,
    int MaxRentalDays
);
