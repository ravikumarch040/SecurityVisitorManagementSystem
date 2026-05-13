using System.Net;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VMS.Domain.Entities;
using VMS.Infrastructure.Persistence;
using VMS.IntegrationTests.Fixtures;
using Xunit;

namespace VMS.IntegrationTests.API;

[Trait("Category", "Integration")]
[Collection(nameof(IntegrationCollection))]
public class TenancyIsolationIntegrationTests(IntegrationTestFixture fixture)
{
    [Fact]
    public async Task AuthenticatedUser_OnlySeesOwnTenantLocations_WhenOtherTenantExistsInDb()
    {
        await SeedSecondTenantWithLocationAsync(fixture.Factory.Services);

        var client = fixture.Factory.CreateClient();
        var token = await client.LoginAsync("admin@vms.local", "Admin@123!");
        client.SetBearer(token);

        var resp = await client.GetAsync("/api/Locations");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await resp.Content.ReadAsStringAsync();
        json.Should().NotContain("Other Tenant Location");
        json.Should().Contain("Main Office");
    }

    private static async Task SeedSecondTenantWithLocationAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (await db.Tenants.IgnoreQueryFilters().AnyAsync(t => t.Name == "Isolation Tenant B"))
            return;

        var t = new Tenant { Name = "Isolation Tenant B", IsActive = true };
        db.Tenants.Add(t);
        await db.SaveChangesAsync();

        db.Locations.Add(new Location
        {
            TenantId = t.Id,
            Name = "Other Tenant Location",
            Address = "1 Other St",
            City = "X",
            Country = "US",
            TimeZone = "UTC",
            IsActive = true
        });
        await db.SaveChangesAsync();
    }
}
