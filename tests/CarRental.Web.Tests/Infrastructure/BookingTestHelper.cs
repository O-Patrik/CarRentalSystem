using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Fleet.Services;
using CarRental.Rentals.Interfaces;

namespace CarRental.Web.Tests.Infrastructure;

public static class BookingTestHelper
{
    public static Guid CreateVehicle(
        CarRentalWebFactory factory)
    {
        using var scope = factory.Services.CreateScope();

        var cars = scope.ServiceProvider
            .GetRequiredService<ICarRepository>();

        var categories = scope.ServiceProvider
            .GetRequiredService<CategoryCatalog>();

        var car = new Car(
            Guid.NewGuid(),
            new LicensePlate("TM99TST"),
            "BMW",
            "X5",
            2025,
            categories.GetByName("SUV"),
            new Mileage(12000));

        cars.Add(car);

        return car.Id;
    }

    public static (DateTime Start, DateTime End)
        CreatePeriod()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(
            "Europe/Bucharest");

        var today = TimeZoneInfo.ConvertTime(
            DateTimeOffset.UtcNow, zone).Date;

        var start = today.AddDays(10).AddHours(10);

        return (start, start.AddDays(3));
    }

    public static async Task<HttpResponseMessage> ReserveAsync(
        HttpClient client,
        Guid carId,
        DateTime start,
        DateTime end)
    {
        var startText = start.ToString(
            "yyyy-MM-ddTHH:mm",
            CultureInfo.InvariantCulture);

        var endText = end.ToString(
            "yyyy-MM-ddTHH:mm",
            CultureInfo.InvariantCulture);

        var path = "/Booking/Checkout" +
            $"?carId={carId}" +
            $"&startDate={Uri.EscapeDataString(startText)}" +
            $"&endDate={Uri.EscapeDataString(endText)}";

        var token = await AuthenticationTestHelper
            .GetAntiforgeryTokenAsync(client, path);

        using var content = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["carId"] = carId.ToString(),
                ["startDate"] = startText,
                ["endDate"] = endText,
                ["__RequestVerificationToken"] = token
            });

        return await client.PostAsync(
            "/Booking/Confirm", content);
    }

    public static async Task<HttpResponseMessage> CancelAsync(
        HttpClient client,
        Guid rentalId)
    {
        var token = await AuthenticationTestHelper
            .GetAntiforgeryTokenAsync(
                client, "/Booking/MyReservations");

        using var content = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["rentalId"] = rentalId.ToString(),
                ["__RequestVerificationToken"] = token
            });

        return await client.PostAsync(
            "/Booking/Cancel", content);
    }
}
