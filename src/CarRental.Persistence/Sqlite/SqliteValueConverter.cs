using System.Globalization;

namespace CarRental.Persistence.Sqlite;

public static class SqliteValueConverter
{
    public static long ToMoney(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount));

        var rounded = decimal.Round(
            amount,
            2,
            MidpointRounding.AwayFromZero);

        if (amount != rounded)
            throw new ArgumentException(
                "Money cannot have more than two decimal places.");

        return checked((long)(amount * 100m));
    }

    public static decimal FromMoney(long amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount));

        return amount / 100m;
    }

    public static string ToDate(
        DateTimeOffset value)
    {
        return value.ToString(
            "O",
            CultureInfo.InvariantCulture);
    }

    public static DateTimeOffset FromDate(
        string value)
    {
        return DateTimeOffset.ParseExact(
            value,
            "O",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None);
    }

    public static string ToId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException(
                "Identifier cannot be empty.");

        return value.ToString("D");
    }

    public static Guid FromId(string value)
    {
        var id = Guid.ParseExact(value, "D");

        if (id == Guid.Empty)
            throw new ArgumentException(
                "Identifier cannot be empty.");

        return id;
    }

    public static int ToBoolean(bool value)
        => value ? 1 : 0;

    public static bool FromBoolean(long value)
    {
        return value switch
        {
            0 => false,
            1 => true,

            _ => throw new ArgumentException(
                "Invalid stored boolean value.")
        };
    }
}
