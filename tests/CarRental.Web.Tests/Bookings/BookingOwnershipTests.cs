using System.Net;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Shared.Enums;
using CarRental.Rentals.Interfaces;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Bookings;

public sealed class BookingOwnershipTests
{
    [Fact]
    public async Task ClientCannotCancelAnotherClientsRental()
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

        using var reservation =
            await BookingTestHelper.ReserveAsync(
                clientA, carId, period.Start, period.End);

        Assert.Equal(
            HttpStatusCode.Redirect,
            reservation.StatusCode);

        using var scope = factory.Services.CreateScope();

        var rentals = scope.ServiceProvider
            .GetRequiredService<IRentalRepository>();

        var rental = Assert.Single(
            rentals.FindByClientId(userA.Id));

        using var cancellation =
            await BookingTestHelper.CancelAsync(
                clientB, rental.Id);

        Assert.Equal(
            HttpStatusCode.Redirect,
            cancellation.StatusCode);

        Assert.NotNull(cancellation.Headers.Location);

        Assert.Contains(
            "/Account/AccessDenied",
            cancellation.Headers.Location!.ToString());

        var stored = rentals.FindById(rental.Id);

        Assert.NotNull(stored);

        Assert.Equal(userA.Id, stored!.ClientId);

        Assert.Equal(
            RentalStatus.Reserved, stored.Status);

        Assert.Null(stored.FinalCost);
    }
}
