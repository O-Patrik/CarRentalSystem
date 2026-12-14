namespace CarRental.Fleet.Models.ValueObjects;

public sealed record LicensePlate
{
    public string Value { get; }

    public LicensePlate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "License plate is required.");

        string normalized = value
            .Trim()
            .Replace(" ", "")
            .Replace("-", "")
            .ToUpperInvariant();

        if (normalized.Length < 2 ||
            normalized.Length > 12 ||
            !normalized.All(char.IsAsciiLetterOrDigit))
        {
            throw new ArgumentException(
                "Invalid license plate.");
        }

        Value = normalized;
    }

    public override string ToString()
    {
        return Value;
    }
}
