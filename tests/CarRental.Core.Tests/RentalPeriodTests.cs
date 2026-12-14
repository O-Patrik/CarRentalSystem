using CarRental.Shared.ValueObjects;
using Xunit;

namespace CarRental.Core.Tests;

public class RentalPeriodTests
{
    private static readonly DateTimeOffset Start =
        new(2030, 1, 10, 10, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(24, 1)]
    [InlineData(25, 2)]
    [InlineData(48, 2)]
    public void Days_RoundsUpStartedDays(
        int hours, int expected)
    {
        var period = new RentalPeriod(
            Start, Start.AddHours(hours));

        Assert.Equal(expected, period.Days);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidPeriod_Throws(int hours)
    {
        Assert.Throws<ArgumentException>(() =>
            new RentalPeriod(
                Start, Start.AddHours(hours)));
    }

    [Theory]
    [InlineData(-24, 0, false)]
    [InlineData(24, 48, true)]
    [InlineData(48, 72, false)]
    [InlineData(0, 48, true)]
    public void Overlaps_DetectsCorrectIntervals(
        int startHours,
        int endHours,
        bool expected)
    {
        var existing = new RentalPeriod(
            Start, Start.AddHours(48));

        var requested = new RentalPeriod(
            Start.AddHours(startHours),
            Start.AddHours(endHours));

        Assert.Equal(
            expected, existing.Overlaps(requested));
    }
}
