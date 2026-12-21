using System.Net;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Security;

public sealed class RateLimitingTests
{
    [Fact]
    public async Task SixthLoginAttempt_IsRateLimited()
    {
        using var factory = new CarRentalWebFactory();

        using var client = factory.CreateTestClient();

        for (var i = 0; i < 5; i++)
        {
            using var response =
                await AuthenticationTestHelper.LoginAsync(
                    client,
                    "unknown_test_user",
                    "IncorrectPassword123!");

            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);
        }

        using var blocked =
            await AuthenticationTestHelper.LoginAsync(
                client,
                "unknown_test_user",
                "IncorrectPassword123!");

        Assert.Equal(
            HttpStatusCode.TooManyRequests,
            blocked.StatusCode);
    }
}
