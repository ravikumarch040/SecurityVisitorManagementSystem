using System.Net;
using FluentAssertions;
using VMS.IntegrationTests.Fixtures;
using Xunit;

namespace VMS.IntegrationTests.API;

[Collection(nameof(IntegrationCollection))]
public class HealthIntegrationTests(IntegrationTestFixture fixture)
{
    [Fact]
    public async Task Health_Returns200()
    {
        var client = fixture.Factory.CreateClient();
        var resp = await client.GetAsync("/health");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
