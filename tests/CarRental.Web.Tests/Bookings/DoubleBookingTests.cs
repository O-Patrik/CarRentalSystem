using System.Net;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Shared.Enums;
using CarRental.Rentals.Interfaces;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Bookings;

public sealed class DoubleBookingTests
{
    [Fact]
    public async Task OverlappingReservations_OnlyOneSucceeds()
    {
        using var factory = new CarRentalWebFactory();

        using var clientA = factory.CreateTestClient();
        using var clientB = factory.CreateTestClient();

        var userA = AuthenticationTestHelper.CreateUser(
            factory, UserRole.Client);

        var userB = AuthenticationTestHelper.CreateUser(
            factory, UserRole.Client);

        var carId = BookingTestHelper.CreateVehicle(factory);

        using var loginA =
            await AuthenticationTestHelper.LoginAsync(
                clientA, userA.Username);

        using var loginB =
            await AuthenticationTestHelper.LoginAsync(
                clientB, userB.Username);

        Assert.Equal(
            HttpStatusCode.Redirect, loginA.StatusCode);

        Assert.Equal(
            HttpStatusCode.Redirect, loginB.StatusCode);

        var period = BookingTestHelper.CreatePeriod();

        var start = period.Start.ToString(
            "yyyy-MM-ddTHH:mm");

        var end = period.End.ToString(
            "yyyy-MM-ddTHH:mm");

        var checkout = "/Booking/Checkout" +
            $"?carId={carId}" +
            $"&startDate={Uri.EscapeDataString(start)}" +
            $"&endDate={Uri.EscapeDataString(end)}";

        var tokenA = await AuthenticationTestHelper
            .GetAntiforgeryTokenAsync(clientA, checkout);

        var tokenB = await AuthenticationTestHelper
            .GetAntiforgeryTokenAsync(clientB, checkout);

        FormUrlEncodedContent CreateContent(string token)
        {
            return new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["carId"] = carId.ToString(),
                    ["startDate"] = start,
                    ["endDate"] = end,
                    ["__RequestVerificationToken"] = token
                });
        }

        using var contentA = CreateContent(tokenA);
        using var contentB = CreateContent(tokenB);

        using var first = await clientA.PostAsync(
            "/Booking/Confirm", contentA);

        using var second = await clientB.PostAsync(
            "/Booking/Confirm", contentB);

        Assert.Equal(
            HttpStatusCode.Redirect, first.StatusCode);

        Assert.Equal(
            HttpStatusCode.Redirect, second.StatusCode);

        using var scope = factory.Services.CreateScope();

        var rentals = scope.ServiceProvider
            .GetRequiredService<IRentalRepository>();

        var rental = Assert.Single(
            rentals.FindByCarId(carId));

        Assert.Equal(userA.Id, rental.ClientId);

        Assert.Equal(
            RentalStatus.Reserved, rental.Status);

        Assert.Empty(
            rentals.FindByClientId(userB.Id));
    }
}
