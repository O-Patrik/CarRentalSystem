using System.Net;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Shared.Enums;
using CarRental.Users.Interfaces;
using CarRental.Web.Tests.Infrastructure;
using Xunit;

namespace CarRental.Web.Tests.Security;

public sealed class SessionValidationTests
{
    [Fact]
    public async Task PasswordChanged_InvalidatesSession()
    {
        using var factory = new CarRentalWebFactory();

        using var client = factory.CreateTestClient();

        var user = AuthenticationTestHelper.CreateUser(
            factory, UserRole.Client);

        using var login =
            await AuthenticationTestHelper.LoginAsync(
                client, user.Username);

        Assert.Equal(
            HttpStatusCode.Redirect,
            login.StatusCode);

        using var before = await client.GetAsync("/Client");

        Assert.Equal(HttpStatusCode.OK, before.StatusCode);

        using (var scope = factory.Services.CreateScope())
        {
            var users = scope.ServiceProvider
                .GetRequiredService<IUserRepository>();

            var hasher = scope.ServiceProvider
                .GetRequiredService<IPasswordHasher>();

            var storedUser = users.FindById(user.Id)!;

            storedUser.ChangePasswordHash(
                hasher.Hash("ChangedPassword456!"));

            users.Update(storedUser);
        }

        using var after = await client.GetAsync("/Client");

        Assert.Equal(
            HttpStatusCode.Redirect,
            after.StatusCode);

        Assert.Contains(
            "/Account/Login",
            after.Headers.Location!.ToString());
    }

    [Fact]
    public async Task DeletedUser_InvalidatesSession()
    {
        using var factory = new CarRentalWebFactory();

        using var client = factory.CreateTestClient();

        var user = AuthenticationTestHelper.CreateUser(
            factory, UserRole.Client);

        using var login =
            await AuthenticationTestHelper.LoginAsync(
                client, user.Username);

        Assert.Equal(
            HttpStatusCode.Redirect,
            login.StatusCode);

        using var before = await client.GetAsync("/Client");

        Assert.Equal(HttpStatusCode.OK, before.StatusCode);

        using (var scope = factory.Services.CreateScope())
        {
            var users = scope.ServiceProvider
                .GetRequiredService<IUserRepository>();

            Assert.True(users.Remove(user.Id));
        }

        using var after = await client.GetAsync("/Client");

        Assert.Equal(
            HttpStatusCode.Redirect,
            after.StatusCode);

        Assert.Contains(
            "/Account/Login",
            after.Headers.Location!.ToString());
    }
}
