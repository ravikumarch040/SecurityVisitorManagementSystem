using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using VMS.Domain.Enums;
using VMS.IntegrationTests.Fixtures;
using Xunit;

namespace VMS.IntegrationTests.API;

[Trait("Category", "Integration")]
[Collection(nameof(IntegrationCollection))]
public class VisitsLifecycleIntegrationTests(IntegrationTestFixture fixture)
{
    [Fact]
    public async Task Invite_PreRegister_QrCheckIn_CheckOut_HappyPath()
    {
        var client = fixture.Factory.CreateClient();
        var token = await client.LoginAsync("admin@vms.local", "Admin@123!");
        client.SetBearer(token);

        var locationsResp = await client.GetAsync("/api/Locations");
        locationsResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var locationsJson = JsonSerializer.Deserialize<JsonElement>(await locationsResp.Content.ReadAsStringAsync(), JsonTestOptions.CamelCase);
        locationsJson.ValueKind.Should().Be(JsonValueKind.Array);
        var loc = locationsJson.EnumerateArray().First();
        var locationId = loc.GetProperty("id").GetGuid();

        var visitorTypesResp = await client.GetAsync($"/api/locations/{locationId}/visitor-types");
        visitorTypesResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var visitorTypesJson = JsonSerializer.Deserialize<JsonElement>(await visitorTypesResp.Content.ReadAsStringAsync(), JsonTestOptions.CamelCase);
        visitorTypesJson.ValueKind.Should().Be(JsonValueKind.Array);
        var vt = visitorTypesJson.EnumerateArray().First();
        var visitorTypeId = vt.GetProperty("id").GetGuid();

        var inviteBody = new
        {
            visitorFirstName = "Jane",
            visitorLastName = "Visitor",
            visitorEmail = $"jane_{Guid.NewGuid():N}@example.com",
            visitorPhone = "555-0100",
            visitorCompany = "Acme",
            locationId,
            visitorTypeId,
            purpose = "Meeting",
            expectedArrival = DateTime.UtcNow.AddHours(1),
            expectedDeparture = (DateTime?)DateTime.UtcNow.AddHours(3)
        };

        var inviteResp = await client.PostAsJsonAsync("/api/Visits/invite", inviteBody, JsonTestOptions.CamelCase);
        inviteResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var visitJson = await inviteResp.Content.ReadFromJsonAsync<JsonElement>(JsonTestOptions.CamelCase);
        var visitId = visitJson!.GetProperty("id").GetGuid();

        var invitationToken = await IntegrationDbHelper.GetInvitationTokenAsync(fixture.Factory.Services, visitId);

        client.ClearAuth();
        var inviteLookup = await client.GetAsync($"/api/Visits/invite/{invitationToken}");
        inviteLookup.StatusCode.Should().Be(HttpStatusCode.OK);
        var publicInvite = JsonSerializer.Deserialize<JsonElement>(await inviteLookup.Content.ReadAsStringAsync(), JsonTestOptions.CamelCase);
        publicInvite.GetProperty("status").GetInt32().Should().Be((int)VisitStatus.Invited);

        var preRegResp = await client.PostAsJsonAsync($"/api/Visits/pre-register/{invitationToken}",
            new { visitorPhone = "555-0200", visitorCompany = "Acme LLC", customFieldValues = (string?)null },
            JsonTestOptions.CamelCase);
        preRegResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var preReg = await preRegResp.Content.ReadFromJsonAsync<JsonElement>(JsonTestOptions.CamelCase);
        preReg!.GetProperty("status").GetInt32().Should().Be((int)VisitStatus.PreRegistered);

        var entryPointId = await IntegrationDbHelper.GetEntryPointIdAsync(fixture.Factory.Services);
        var qrContent = IntegrationDbHelper.GetQrContent(fixture.Factory.Services, visitId);

        var checkInResp = await client.PostAsJsonAsync("/api/Visits/kiosk/check-in/qr",
            new { qrContent, entryPointId }, JsonTestOptions.CamelCase);
        checkInResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var checkedIn = await checkInResp.Content.ReadFromJsonAsync<JsonElement>(JsonTestOptions.CamelCase);
        checkedIn!.GetProperty("status").GetInt32().Should().Be((int)VisitStatus.CheckedIn);

        var checkOutResp = await client.PostAsJsonAsync("/api/Visits/kiosk/check-out",
            new { visitId }, JsonTestOptions.CamelCase);
        checkOutResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var done = await checkOutResp.Content.ReadFromJsonAsync<JsonElement>(JsonTestOptions.CamelCase);
        done!.GetProperty("status").GetInt32().Should().Be((int)VisitStatus.CheckedOut);
    }

    [Fact]
    public async Task QrCheckIn_InvalidQr_Returns400()
    {
        var client = fixture.Factory.CreateClient();
        var entryPointId = await IntegrationDbHelper.GetEntryPointIdAsync(fixture.Factory.Services);
        var resp = await client.PostAsJsonAsync("/api/Visits/kiosk/check-in/qr",
            new { qrContent = "not-a-valid-qr", entryPointId }, JsonTestOptions.CamelCase);
        resp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
