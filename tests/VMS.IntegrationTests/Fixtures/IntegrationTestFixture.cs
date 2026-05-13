using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;
using VMS.Domain.Entities;
using VMS.Infrastructure.Persistence;

namespace VMS.IntegrationTests.Fixtures;

public sealed class IntegrationTestFixture : IAsyncLifetime
{
    private PostgreSqlContainer _postgres = null!;
    private RedisContainer _redis = null!;

    public VmsApiFactory Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        _postgres = new PostgreSqlBuilder()
            .WithImage("postgres:16-alpine")
            .WithDatabase("vms_test")
            .WithUsername("vms")
            .WithPassword("vms_test_pwd")
            .Build();

        _redis = new RedisBuilder()
            .WithImage("redis:7-alpine")
            .Build();

        await _postgres.StartAsync();
        await _redis.StartAsync();

        var pg = _postgres.GetConnectionString();
        var redis = _redis.GetConnectionString();

        Factory = new VmsApiFactory(pg, redis);
        using var client = Factory.CreateClient();

        await SeedEntryPointAsync();
    }

    private async Task SeedEntryPointAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (await db.EntryPoints.AnyAsync())
            return;

        var location = await db.Locations.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync();
        if (location == null)
            return;

        db.EntryPoints.Add(new EntryPoint
        {
            TenantId = location.TenantId,
            LocationId = location.Id,
            Name = "Test Entry",
            IsActive = true
        });
        await db.SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        await _postgres.DisposeAsync();
        await _redis.DisposeAsync();
    }
}
