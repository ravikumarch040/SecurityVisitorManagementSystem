using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using VMS.IntegrationTests.Fixtures;
using Xunit;

namespace VMS.IntegrationTests.API;

[Collection(nameof(IntegrationCollection))]
public class AuthIntegrationTests(IntegrationTestFixture fixture)
{
    [Fact]
    public async Task Login_InvalidPassword_Returns401()
    {
        var client = fixture.Factory.CreateClient();
        var resp = await client.PostAsJsonAsync("/api/Auth/login",
            new { email = "admin@vms.local", password = "WrongPassword!" }, JsonTestOptions.CamelCase);
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_Valid_Returns200_WithAccessToken()
    {
        var client = fixture.Factory.CreateClient();
        var resp = await client.PostAsJsonAsync("/api/Auth/login",
            new { email = "admin@vms.local", password = "Admin@123!" }, JsonTestOptions.CamelCase);
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await resp.Content.ReadFromJsonAsync<AuthResponseDto>(JsonTestOptions.CamelCase);
        body!.AccessToken.Should().NotBeNullOrEmpty();
        body.Email.Should().Be("admin@vms.local");
    }

    [Fact]
    public async Task Register_NewTenant_Returns200()
    {
        var client = fixture.Factory.CreateClient();
        var email = $"newtenant_{Guid.NewGuid():N}@test.local";
        var resp = await client.PostAsJsonAsync("/api/Auth/register", new
        {
            email,
            password = "Register@123!",
            firstName = "Test",
            lastName = "User",
            tenantName = "Test Tenant " + Guid.NewGuid().ToString("N")[..8]
        }, JsonTestOptions.CamelCase);
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await resp.Content.ReadFromJsonAsync<AuthResponseDto>(JsonTestOptions.CamelCase);
        body!.AccessToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns400()
    {
        var client = fixture.Factory.CreateClient();
        var email = $"dup_{Guid.NewGuid():N}@test.local";
        var payload = new
        {
            email,
            password = "Register@123!",
            firstName = "A",
            lastName = "B",
            tenantName = "T1"
        };
        (await client.PostAsJsonAsync("/api/Auth/register", payload, JsonTestOptions.CamelCase))
            .EnsureSuccessStatusCode();
        var resp2 = await client.PostAsJsonAsync("/api/Auth/register", payload, JsonTestOptions.CamelCase);
        resp2.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private sealed record AuthResponseDto(string AccessToken, string Email);
}
