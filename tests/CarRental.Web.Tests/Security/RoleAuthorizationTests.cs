using System.Net;
using CarRental.Shared.Enums;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Security;

public sealed class RoleAuthorizationTests
{
    [Theory]
    [InlineData(UserRole.Administrator, "/AdminFleet", true)]
    [InlineData(UserRole.Administrator, "/AdminRentals", true)]
    [InlineData(UserRole.Administrator, "/AdminAnalytics", true)]
    [InlineData(UserRole.Administrator, "/AdminAnalytics/Export?report=category-revenue", true)]

    [InlineData(UserRole.Administrator, "/Booking", false)]
    [InlineData(UserRole.Administrator, "/Client", false)]
    [InlineData(UserRole.Administrator, "/Client/History", false)]
    [InlineData(UserRole.Administrator, "/Booking/MyReservations", false)]

    [InlineData(UserRole.Client, "/Booking", true)]
    [InlineData(UserRole.Client, "/Client", true)]
    [InlineData(UserRole.Client, "/Client/History", true)]
    [InlineData(UserRole.Client, "/Booking/MyReservations", true)]

    [InlineData(UserRole.Client, "/AdminFleet", false)]
    [InlineData(UserRole.Client, "/AdminRentals", false)]
    [InlineData(UserRole.Client, "/AdminAnalytics", false)]
    [InlineData(UserRole.Client, "/AdminAnalytics/Export?report=category-revenue", false)]

    [InlineData(UserRole.Client, "/Catalog", true)]
    [InlineData(UserRole.Administrator, "/Catalog", true)]
    public async Task Endpoint_EnforcesRole(
        UserRole role,
        string path,
        bool allowed)
    {
        using var factory = new CarRentalWebFactory();

        using var client = factory.CreateTestClient();

        var user = AuthenticationTestHelper.CreateUser(
            factory, role);

        using var login =
            await AuthenticationTestHelper.LoginAsync(
                client, user.Username);

        Assert.Equal(
            HttpStatusCode.Redirect,
            login.StatusCode);

        using var response = await client.GetAsync(path);

        if (allowed)
        {
            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);
        }
        else
        {
            Assert.Equal(
                HttpStatusCode.Redirect,
                response.StatusCode);

            Assert.NotNull(response.Headers.Location);

            Assert.Contains(
                "/Account/AccessDenied",
                response.Headers.Location!.ToString());
        }
    }
}
