using System.Net;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Security;

public sealed class AntiforgeryTests
    : IClassFixture<CarRentalWebFactory>
{
    private readonly CarRentalWebFactory _factory;

    public AntiforgeryTests(
        CarRentalWebFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("/Account/Login")]
    [InlineData("/Account/Register")]
    public async Task PostWithoutToken_IsRejected(
        string path)
    {
        using var client = _factory.CreateTestClient();

        using var content = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Username"] = "testuser",
                ["Password"] = "TestPassword123!"
            });

        var response = await client.PostAsync(
            path, content);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
}
