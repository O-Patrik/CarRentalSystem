using CarRental.Shared.Configuration;

namespace CarRental.Web.ViewModels.AdminSettings;

public sealed record PricingSummary(
    string Category,
    decimal BaseDailyRate,
    decimal EffectiveDailyRate,
    decimal SevenDayPrice);

public sealed class AdminSettingsViewModel
{
    public required RentalRulesOptions Rules { get; init; }

    public required IReadOnlyList<PricingSummary>
        Categories { get; init; }

    public required string StorageProvider { get; init; }

    public required string RuntimeVersion { get; init; }

    public required string EnvironmentName { get; init; }
}
