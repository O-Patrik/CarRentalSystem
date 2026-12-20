using CarRental.Reports.Models;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class ReportPeriodTests
{
    private static readonly DateTimeOffset Start =
        new(2026, 11, 1, 0, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(30)]
    public void TotalDays_ReturnsCorrectDuration(int days)
    {
        var period = new ReportPeriod(
            Start, Start.AddDays(days));

        Assert.Equal((double)days, period.TotalDays);
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(15, true)]
    [InlineData(30, false)]
    public void Contains_UsesExclusiveEnd(
        int offset, bool expected)
    {
        var period = new ReportPeriod(
            Start, Start.AddDays(30));

        Assert.Equal(
            expected,
            period.Contains(Start.AddDays(offset)));
    }

    [Fact]
    public void Constructor_RejectsInvalidPeriods()
    {
        Assert.Throws<ArgumentException>(() =>
            new ReportPeriod(Start, Start));

        Assert.Throws<ArgumentException>(() =>
            new ReportPeriod(Start, Start.AddDays(-1)));
    }
}
