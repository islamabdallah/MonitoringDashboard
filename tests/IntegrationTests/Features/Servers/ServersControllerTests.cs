using FluentAssertions;
using IntegrationTests.Helpers;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace IntegrationTests.Features.Servers;

public class ServersControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ServersControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;

        _client = factory.CreateClient();
    }

    private async Task<string> GetTokenAsync()
    {
        var loginRequest = new { Email = "admin@test.com", Password = "Admin@123" };
        var loginResponse = await _client.PostAsJsonAsync("/api/v1/auth/login", loginRequest);
        loginResponse.EnsureSuccessStatusCode();

        var json = await loginResponse.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        if (root.GetProperty("data").TryGetProperty("accessToken", out var token))
            return token.GetString()!;

        throw new Exception($"No data.accessToken in response: {json}");
    }

    private async Task AuthenticateAsync()
    {
        var token = await GetTokenAsync();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    [Fact]
    public async Task GetServers_Unauthenticated_Returns401()
    {

        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/v1/servers");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetServers_Authenticated_Returns200()
    {
        await AuthenticateAsync();
        var response = await _client.GetAsync("/api/v1/servers");
        var body = await response.Content.ReadAsStringAsync();
        response.StatusCode.Should().Be(HttpStatusCode.OK, $"Body: {body}");
    }

    [Fact]
    public async Task CreateServer_ValidRequest_Returns201()
    {
        await AuthenticateAsync();

        var request = new
        {
            Name        = "Integration Test Server",
            Host        = "10.0.0.1",
            Port        = 8080,
            Description = "Created in integration test",
            Environment = "Test",
            Tags        = "test"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/servers", request);
        var body = await response.Content.ReadAsStringAsync();
        response.StatusCode.Should().Be(HttpStatusCode.Created, $"Body: {body}");
    }

    [Fact]
    public async Task CreateServer_InvalidPort_Returns400()
    {
        await AuthenticateAsync();

        var request = new
        {
            Name = "Bad Server",
            Host = "10.0.0.2",
            Port = 99999
        };

        var response = await _client.PostAsJsonAsync("/api/v1/servers", request);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetServerById_NonExistent_Returns404()
    {
        await AuthenticateAsync();
        var response = await _client.GetAsync($"/api/v1/servers/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
