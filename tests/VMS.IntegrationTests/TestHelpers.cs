using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VMS.Application.Common.Interfaces;
using VMS.Domain.Entities;
using VMS.Infrastructure.Persistence;

namespace VMS.IntegrationTests;

internal static class JsonTestOptions
{
    public static readonly JsonSerializerOptions CamelCase = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };
}

internal static class HttpClientExtensions
{
    public static async Task<string> LoginAsync(this HttpClient client, string email, string password)
    {
        var resp = await client.PostAsJsonAsync("/api/Auth/login", new { email, password }, JsonTestOptions.CamelCase);
        var json = await resp.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException($"Login failed: {resp.StatusCode} {json}");
        return doc.RootElement.GetProperty("accessToken").GetString()!;
    }

    public static void SetBearer(this HttpClient client, string token) =>
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    public static void ClearAuth(this HttpClient client) =>
        client.DefaultRequestHeaders.Authorization = null;
}

internal static class IntegrationDbHelper
{
    public static async Task<string> GetInvitationTokenAsync(IServiceProvider services, Guid visitId)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var visit = await db.Visits.IgnoreQueryFilters().FirstOrDefaultAsync(v => v.Id == visitId);
        return visit?.InvitationToken ?? throw new InvalidOperationException("Visit not found");
    }

    public static string GetQrContent(IServiceProvider services, Guid visitId)
    {
        using var scope = services.CreateScope();
        var qr = scope.ServiceProvider.GetRequiredService<IQrCodeService>();
        return qr.GenerateVisitQrContent(visitId);
    }

    public static async Task<Guid> GetEntryPointIdAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var ep = await db.EntryPoints.IgnoreQueryFilters().AsNoTracking().FirstAsync();
        return ep.Id;
    }

    public static async Task<Location> GetLocationAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.Locations.IgnoreQueryFilters().AsNoTracking().OrderBy(x => x.Name).FirstAsync();
    }

    public static async Task<Guid> GetTenantIdAsync(IServiceProvider services)
    {
        var location = await GetLocationAsync(services);
        return location.TenantId;
    }
}
