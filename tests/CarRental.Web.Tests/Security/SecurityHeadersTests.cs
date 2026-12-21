using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Security;

public sealed class SecurityHeadersTests
    : IClassFixture<CarRentalWebFactory>
{
    private readonly CarRentalWebFactory _factory;

    public SecurityHeadersTests(
        CarRentalWebFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("X-Content-Type-Options", "nosniff")]
    [InlineData("X-Frame-Options", "DENY")]
    [InlineData("Referrer-Policy", "strict-origin-when-cross-origin")]
    [InlineData("Permissions-Policy", "camera=()")]
    [InlineData("Content-Security-Policy", "frame-ancestors 'none'")]
    [InlineData("Content-Security-Policy", "object-src 'none'")]
    public async Task Response_ContainsSecurityHeader(
        string name,
        string expected)
    {
        using var client = _factory.CreateTestClient();

        var response = await client.GetAsync("/");

        response.EnsureSuccessStatusCode();

        Assert.True(
            response.Headers.TryGetValues(
                name, out var values));

        Assert.Contains(
            expected,
            string.Join(";", values!));
    }
}
