using System.Net;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Security;

public sealed class AnonymousAccessTests
    : IClassFixture<CarRentalWebFactory>
{
    private readonly CarRentalWebFactory _factory;

    public AnonymousAccessTests(
        CarRentalWebFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Catalog")]
    [InlineData("/Account/Login")]
    [InlineData("/Account/Register")]
    public async Task PublicPages_AreAccessible(
        string path)
    {
        using var client = _factory.CreateTestClient();

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("/AdminFleet")]
    [InlineData("/AdminRentals")]
    [InlineData("/AdminAnalytics")]
    [InlineData("/AdminAnalytics/Export?report=category-revenue")]
    [InlineData("/Client")]
    [InlineData("/Client/History")]
    [InlineData("/Booking")]
    [InlineData("/Booking/MyReservations")]
    public async Task ProtectedPages_RequireAuthentication(
        string path)
    {
        using var client = _factory.CreateTestClient();

        var response = await client.GetAsync(path);

        Assert.Equal(
            HttpStatusCode.Redirect,
            response.StatusCode);

        Assert.NotNull(response.Headers.Location);

        Assert.Contains(
            "/Account/Login",
            response.Headers.Location!.ToString());
    }
}
