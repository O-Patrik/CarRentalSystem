using System.Net;
using CarRental.Shared.Enums;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Reporting;

public sealed class ReportExportTests
{
    [Theory]
    [InlineData("category-revenue")]
    [InlineData("fleet-utilization")]
    [InlineData("vehicle-revenue")]
    public async Task Administrator_CanDownloadCsv(
        string report)
    {
        using var factory = new CarRentalWebFactory();
        using var client = factory.CreateTestClient();

        var user = AuthenticationTestHelper.CreateUser(
            factory, UserRole.Administrator);

        using var login =
            await AuthenticationTestHelper.LoginAsync(
                client, user.Username);

        Assert.Equal(
            HttpStatusCode.Redirect, login.StatusCode);

        using var response = await client.GetAsync(
            $"/AdminAnalytics/Export?report={report}");

        Assert.Equal(
            HttpStatusCode.OK, response.StatusCode);

        Assert.Equal(
            "text/csv",
            response.Content.Headers.ContentType?.MediaType);

        var disposition =
            response.Content.Headers.ContentDisposition;

        Assert.NotNull(disposition);

        Assert.Equal(
            "attachment", disposition!.DispositionType);

        Assert.Contains(
            report, disposition.ToString());

        Assert.Contains(
            ".csv", disposition.ToString());

        var bytes =
            await response.Content.ReadAsByteArrayAsync();

        Assert.True(bytes.Length > 3);

        Assert.Equal(
            new byte[] { 0xEF, 0xBB, 0xBF },
            bytes.Take(3).ToArray());
    }

    [Fact]
    public async Task UnknownReport_IsRejected()
    {
        using var factory = new CarRentalWebFactory();
        using var client = factory.CreateTestClient();

        var user = AuthenticationTestHelper.CreateUser(
            factory, UserRole.Administrator);

        using var login =
            await AuthenticationTestHelper.LoginAsync(
                client, user.Username);

        Assert.Equal(
            HttpStatusCode.Redirect, login.StatusCode);

        using var response = await client.GetAsync(
            "/AdminAnalytics/Export?report=unknown");

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
}
