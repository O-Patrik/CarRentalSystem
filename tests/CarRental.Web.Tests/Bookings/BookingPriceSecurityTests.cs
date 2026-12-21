using System.Net;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Shared.Enums;
using CarRental.Rentals.Interfaces;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Bookings;

public sealed class BookingPriceSecurityTests
{
    [Fact]
    public async Task ClientSuppliedPrice_IsIgnored()
    {
        using var factory = new CarRentalWebFactory();
        using var client = factory.CreateTestClient();

        var user = AuthenticationTestHelper.CreateUser(
            factory, UserRole.Client);

        var carId = BookingTestHelper.CreateVehicle(factory);

        using var login =
            await AuthenticationTestHelper.LoginAsync(
                client, user.Username);

        Assert.Equal(
            HttpStatusCode.Redirect, login.StatusCode);

        var period = BookingTestHelper.CreatePeriod();

        var start = period.Start.ToString(
            "yyyy-MM-ddTHH:mm");

        var end = period.End.ToString(
            "yyyy-MM-ddTHH:mm");

        var checkout = "/Booking/Checkout" +
            $"?carId={carId}" +
            $"&startDate={Uri.EscapeDataString(start)}" +
            $"&endDate={Uri.EscapeDataString(end)}";

        var token = await AuthenticationTestHelper
            .GetAntiforgeryTokenAsync(client, checkout);

        using var content = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["carId"] = carId.ToString(),
                ["startDate"] = start,
                ["endDate"] = end,
                ["totalPrice"] = "1",
                ["reservedPrice"] = "1",
                ["dailyRate"] = "1",
                ["__RequestVerificationToken"] = token
            });

        using var response = await client.PostAsync(
            "/Booking/Confirm", content);

        Assert.Equal(
            HttpStatusCode.Redirect,
            response.StatusCode);

        using var scope = factory.Services.CreateScope();

        var rentals = scope.ServiceProvider
            .GetRequiredService<IRentalRepository>();

        var rental = Assert.Single(
            rentals.FindByClientId(user.Id));

        Assert.Equal(750m, rental.ReservedPrice);
    }
}
