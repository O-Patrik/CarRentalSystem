using System.Net;
using CarRental.Shared.Enums;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Security;

public sealed class LoginTests
{
    [Theory]
    [InlineData(UserRole.Client, "/Client")]
    [InlineData(UserRole.Administrator, "/AdminFleet")]
    public async Task ValidCredentials_CreateSession(
        UserRole role,
        string protectedPath)
    {
        using var factory = new CarRentalWebFactory();

        using var client = factory.CreateTestClient();

        var user = AuthenticationTestHelper.CreateUser(
            factory, role);

        using var login =
            await AuthenticationTestHelper.LoginAsync(
                client, user.Username);

        Assert.Equal(
            HttpStatusCode.Redirect,
            login.StatusCode);

        using var response = await client.GetAsync(
            protectedPath);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    [Fact]
    public async Task InvalidPassword_DoesNotCreateSession()
    {
        using var factory = new CarRentalWebFactory();

        using var client = factory.CreateTestClient();

        var user = AuthenticationTestHelper.CreateUser(
            factory, UserRole.Client);

        using var login =
            await AuthenticationTestHelper.LoginAsync(
                client,
                user.Username,
                "IncorrectPassword123!");

        Assert.Equal(
            HttpStatusCode.OK,
            login.StatusCode);

        using var response = await client.GetAsync(
            "/Client");

        Assert.Equal(
            HttpStatusCode.Redirect,
            response.StatusCode);

        Assert.Contains(
            "/Account/Login",
            response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task UnknownUser_DoesNotCreateSession()
    {
        using var factory = new CarRentalWebFactory();

        using var client = factory.CreateTestClient();

        using var login =
            await AuthenticationTestHelper.LoginAsync(
                client, "unknown_test_user");

        Assert.Equal(
            HttpStatusCode.OK,
            login.StatusCode);

        using var response = await client.GetAsync(
            "/Client");

        Assert.Equal(
            HttpStatusCode.Redirect,
            response.StatusCode);

        Assert.Contains(
            "/Account/Login",
            response.Headers.Location!.ToString());
    }
}
