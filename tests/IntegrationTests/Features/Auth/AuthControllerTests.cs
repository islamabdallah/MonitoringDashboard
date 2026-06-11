using FluentAssertions;
using IntegrationTests.Helpers;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace IntegrationTests.Features.Auth;

public class AuthControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_ValidCredentials_Returns200WithTokens()
    {
        var request = new { Email = "admin@test.com", Password = "Admin@123" };

        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(json);
        
        var root = doc.RootElement;

        root.GetProperty("success").GetBoolean().Should().BeTrue();

        var data = root.GetProperty("data");
        
        data.TryGetProperty("accessToken", out _).Should().BeTrue($"Response should contain data.accessToken. Got: {json}");
    }

    [Fact]
    public async Task Login_InvalidCredentials_Returns403()
    {
        var request = new { Email = "admin@test.com", Password = "WrongPassword!" };
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", request);
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Login_InvalidEmail_Returns400()
    {
        var request = new { Email = "notvalidemail", Password = "Admin@123" };
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", request);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_ValidRequest_Returns201()
    {
        var request = new
        {
            Username        = "brandnewuser",
            Email           = "brandnewuser@test.com",
            Password        = "BrandNew@123",
            ConfirmPassword = "BrandNew@123"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", request);
        var body = await response.Content.ReadAsStringAsync();
        response.StatusCode.Should().Be(HttpStatusCode.Created, $"Body: {body}");
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns400()
    {

        var request = new
        {
            Username        = "dupuser",
            Email           = "admin@test.com",
            Password        = "Dup@12345",
            ConfirmPassword = "Dup@12345"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", request);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetServers_WithoutToken_Returns401()
    {
        var response = await _client.GetAsync("/api/v1/servers");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
