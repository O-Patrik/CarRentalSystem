using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Users.Interfaces;
using CarRental.Users.Models;
using CarRental.Shared.Enums;
using Xunit;

namespace CarRental.Web.Tests.Infrastructure;

public static class AuthenticationTestHelper
{
    public const string Password = "IntegrationTest123!";

    public static User CreateUser(
        CarRentalWebFactory factory,
        UserRole role)
    {
        using var scope = factory.Services.CreateScope();

        var users = scope.ServiceProvider
            .GetRequiredService<IUserRepository>();

        var hasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher>();

        var username = "test_" +
            Guid.NewGuid().ToString("N")[..20];

        var user = new User(
            Guid.NewGuid(),
            username,
            hasher.Hash(Password),
            role);

        users.Add(user);

        return user;
    }

    public static async Task<string> GetAntiforgeryTokenAsync(
        HttpClient client,
        string path)
    {
        using var response = await client.GetAsync(path);

        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync();

        var match = Regex.Match(
            html,
            @"<input\b(?=[^>]*\bname=""__RequestVerificationToken"")(?=[^>]*\bvalue=""([^""]+)"")[^>]*>",
            RegexOptions.IgnoreCase);

        Assert.True(
            match.Success,
            "Antiforgery token not found.");

        return WebUtility.HtmlDecode(
            match.Groups[1].Value);
    }

    public static async Task<HttpResponseMessage> LoginAsync(
        HttpClient client,
        string username,
        string password = Password)
    {
        var token = await GetAntiforgeryTokenAsync(
            client, "/Account/Login");

        using var content = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Username"] = username,
                ["Password"] = password,
                ["__RequestVerificationToken"] = token
            });

        return await client.PostAsync(
            "/Account/Login", content);
    }
}
