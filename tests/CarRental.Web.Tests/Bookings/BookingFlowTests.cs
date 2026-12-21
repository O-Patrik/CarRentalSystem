using System.Net;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Shared.Enums;
using CarRental.Rentals.Interfaces;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Bookings;

public sealed class BookingFlowTests
{
    [Fact]
    public async Task ValidReservation_IsPersisted()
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

        using var response =
            await BookingTestHelper.ReserveAsync(
                client, carId, period.Start, period.End);

        Assert.Equal(
            HttpStatusCode.Redirect, response.StatusCode);

        using var scope = factory.Services.CreateScope();

        var rentals = scope.ServiceProvider
            .GetRequiredService<IRentalRepository>();

        var rental = Assert.Single(
            rentals.FindByClientId(user.Id));

        Assert.Equal(carId, rental.CarId);

        Assert.Equal(
            RentalStatus.Reserved, rental.Status);

        Assert.Equal(750m, rental.ReservedPrice);
    }

    [Fact]
    public async Task EarlyCancellation_HasNoFee()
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

        using var reservation =
            await BookingTestHelper.ReserveAsync(
                client, carId, period.Start, period.End);

        Assert.Equal(
            HttpStatusCode.Redirect,
            reservation.StatusCode);

        using var scope = factory.Services.CreateScope();

        var rentals = scope.ServiceProvider
            .GetRequiredService<IRentalRepository>();

        var rental = Assert.Single(
            rentals.FindByClientId(user.Id));

        using var cancellation =
            await BookingTestHelper.CancelAsync(
                client, rental.Id);

        Assert.Equal(
            HttpStatusCode.Redirect,
            cancellation.StatusCode);

        var updated = rentals.FindById(rental.Id);

        Assert.NotNull(updated);

        Assert.Equal(
            RentalStatus.Cancelled, updated!.Status);

        Assert.Equal(0m, updated.FinalCost);
    }
}
