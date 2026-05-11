using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Infrastructure.Persistence;

namespace VMS.UnitTests._TestSupport;

public sealed class TestTenantContext : ITenantContext
{
    public Guid? TenantId { get; private set; }

    public void SetTenantId(Guid tenantId) => TenantId = tenantId;
}

public static class InMemoryDbContextFactory
{
    public static (AppDbContext Db, TestTenantContext Tenant) Create(Guid tenantId)
    {
        var tenantContext = new TestTenantContext();
        tenantContext.SetTenantId(tenantId);

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var db = new AppDbContext(options, tenantContext);
        return (db, tenantContext);
    }
}
