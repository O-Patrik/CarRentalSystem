using System.Net;
using CarRental.Shared.Enums;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Catalog;

public sealed class VehicleDetailsTests
{
    [Fact]
    public async Task AnonymousUser_CanViewVehicleDetails()
    {
        using var factory = new CarRentalWebFactory();
        using var client = factory.CreateTestClient();

        var carId = BookingTestHelper.CreateVehicle(factory);

        using var response = await client.GetAsync(
            $"/Catalog/Details/{carId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var html = await response.Content.ReadAsStringAsync();

        Assert.Contains("BMW", html);
        Assert.Contains("X5", html);
        Assert.Contains("Reserve this vehicle", html);
        Assert.Contains(carId.ToString(), html);
    }

    [Fact]
    public async Task UnknownVehicle_ReturnsNotFound()
    {
        using var factory = new CarRentalWebFactory();
        using var client = factory.CreateTestClient();

        using var response = await client.GetAsync(
            $"/Catalog/Details/{Guid.NewGuid()}");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [Fact]
    public async Task Catalog_ContainsVehicleDetailsLink()
    {
        using var factory = new CarRentalWebFactory();
        using var client = factory.CreateTestClient();

        var carId = BookingTestHelper.CreateVehicle(factory);

        var html = await client.GetStringAsync("/Catalog");

        Assert.Contains(
            $"/Catalog/Details/{carId}", html);

        Assert.Contains("View details", html);
    }

    [Fact]
    public async Task AnonymousCheckout_RedirectsToLogin()
    {
        using var factory = new CarRentalWebFactory();
        using var client = factory.CreateTestClient();

        var carId = BookingTestHelper.CreateVehicle(factory);

        var start = DateTime.Today.AddDays(10).AddHours(10);
        var end = start.AddDays(3);

        var url =
            $"/Booking/Checkout?carId={carId}" +
            $"&startDate={start:yyyy-MM-ddTHH:mm}" +
            $"&endDate={end:yyyy-MM-ddTHH:mm}";

        using var response = await client.GetAsync(url);

        Assert.Equal(
            HttpStatusCode.Redirect, response.StatusCode);

        var location = response.Headers.Location!.ToString();

        Assert.Contains("/Account/Login", location);
        Assert.Contains("ReturnUrl", location);
        Assert.Contains(carId.ToString(), location);
    }

    [Fact]
    public async Task Client_CanOpenDirectCheckout()
    {
        using var factory = new CarRentalWebFactory();
        using var client = factory.CreateTestClient();

        var carId = BookingTestHelper.CreateVehicle(factory);

        var user = AuthenticationTestHelper.CreateUser(
            factory, UserRole.Client);

        using var login =
            await AuthenticationTestHelper.LoginAsync(
                client, user.Username);

        Assert.Equal(
            HttpStatusCode.Redirect, login.StatusCode);

        var start = DateTime.Today.AddDays(10).AddHours(10);
        var end = start.AddDays(3);

        using var response = await client.GetAsync(
            $"/Booking/Checkout?carId={carId}" +
            $"&startDate={start:yyyy-MM-ddTHH:mm}" +
            $"&endDate={end:yyyy-MM-ddTHH:mm}");

        Assert.Equal(
            HttpStatusCode.OK, response.StatusCode);

        var html = await response.Content.ReadAsStringAsync();

        Assert.Contains("BMW", html);
        Assert.Contains("X5", html);
        Assert.Contains(carId.ToString(), html);
        Assert.Contains("__RequestVerificationToken", html);
    }

    [Fact]
    public async Task Administrator_CannotBookFromDetails()
    {
        using var factory = new CarRentalWebFactory();
        using var client = factory.CreateTestClient();

        var carId = BookingTestHelper.CreateVehicle(factory);

        var user = AuthenticationTestHelper.CreateUser(
            factory, UserRole.Administrator);

        using var login =
            await AuthenticationTestHelper.LoginAsync(
                client, user.Username);

        Assert.Equal(
            HttpStatusCode.Redirect, login.StatusCode);

        var html = await client.GetStringAsync(
            $"/Catalog/Details/{carId}");

        Assert.DoesNotContain("direct-booking-form", html);
        Assert.Contains("through client accounts", html);
    }
}
