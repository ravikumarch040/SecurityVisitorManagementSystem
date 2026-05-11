using System.Net;
using FluentAssertions;
using VMS.IntegrationTests.Fixtures;
using Xunit;

namespace VMS.IntegrationTests.API;

[Trait("Category", "Integration")]
[Collection(nameof(IntegrationCollection))]
public class ControllerCoverageIntegrationTests(IntegrationTestFixture fixture)
{
    [Fact]
    public async Task Anonymous_PrimaryProtectedControllers_ReturnUnauthorized()
    {
        var location = await IntegrationDbHelper.GetLocationAsync(fixture.Factory.Services);
        var tenantId = location.TenantId;

        var client = fixture.Factory.CreateClient();
        var paths = new[]
        {
            "/api/Locations",
            $"/api/Tenants/{tenantId}",
            "/api/Users",
            "/api/Dashboard/summary",
            "/api/Security/watchlist",
            "/api/Notifications",
            "/api/admin/audit-log",
            "/api/Reports/analytics",
            "/api/Webhooks",
            $"/api/locations/{location.Id}/visitor-types",
            "/api/Integrations",
            "/api/Deliveries",
            "/api/Visits/current"
        };

        foreach (var path in paths)
        {
            var resp = await client.GetAsync(path);
            resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized, "protected route {0} must require auth", path);
        }
    }

    [Fact]
    public async Task AuthenticatedAdmin_PrimaryControllers_DoNotReturnUnauthorized()
    {
        var location = await IntegrationDbHelper.GetLocationAsync(fixture.Factory.Services);
        var tenantId = location.TenantId;

        var client = fixture.Factory.CreateClient();
        var token = await client.LoginAsync("admin@vms.local", "Admin@123!");
        client.SetBearer(token);

        var paths = new[]
        {
            "/api/Locations",
            $"/api/Tenants/{tenantId}",
            "/api/Users",
            "/api/Dashboard/summary",
            "/api/Security/watchlist",
            "/api/Notifications",
            "/api/admin/data-retention",
            "/api/Reports/analytics",
            "/api/Webhooks",
            $"/api/locations/{location.Id}/visitor-types",
            "/api/Integrations",
            "/api/Deliveries",
            "/api/Visits/current"
        };

        foreach (var path in paths)
        {
            var resp = await client.GetAsync(path);
            resp.StatusCode.Should().NotBe(HttpStatusCode.Unauthorized, "route {0} should be accessible with auth", path);
        }
    }
}
