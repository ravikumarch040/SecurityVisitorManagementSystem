using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Features.Visits.Commands;
using VMS.Domain.Entities;
using VMS.Domain.Enums;
using VMS.Infrastructure.Persistence;
using VMS.UnitTests._TestSupport;
using Xunit;

namespace VMS.UnitTests.Application.Visits;

public class CheckOutCommandHandlerTests
{
    [Fact]
    [Trait("TestCase", "TC-VISIT-CHK-01")]
    public async Task Handle_WhenVisitNotFound_ReturnsFailure()
    {
        var tenantId = Guid.NewGuid();
        var (db, _) = InMemoryDbContextFactory.Create(tenantId);

        var handler = new CheckOutCommandHandler(db);
        var result = await handler.Handle(new CheckOutCommand(Guid.NewGuid()), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Visit not found");
    }

    [Fact]
    [Trait("TestCase", "TC-VISIT-CHK-02")]
    public async Task Handle_WhenNotCheckedIn_ReturnsFailure()
    {
        var tenantId = Guid.NewGuid();
        var (db, _) = InMemoryDbContextFactory.Create(tenantId);
        await SeedMinimalVisitAsync(db, tenantId, VisitStatus.Invited);

        var visit = await db.Visits.FirstAsync();
        var handler = new CheckOutCommandHandler(db);
        var result = await handler.Handle(new CheckOutCommand(visit.Id), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
    }

    private static async Task SeedMinimalVisitAsync(AppDbContext db, Guid tenantId, VisitStatus status)
    {
        var location = new Location { TenantId = tenantId, Name = "L", Address = "a", City = "c", Country = "US", TimeZone = "UTC", IsActive = true };
        db.Locations.Add(location);
        await db.SaveChangesAsync();
        var vt = new VisitorType { TenantId = tenantId, LocationId = location.Id, Name = "G", SortOrder = 1 };
        db.VisitorTypes.Add(vt);
        var visitor = new Visitor { TenantId = tenantId, FirstName = "X", LastName = "Y", Email = "x@y.com" };
        db.Visitors.Add(visitor);
        await db.SaveChangesAsync();
        db.Visits.Add(new Visit
        {
            TenantId = tenantId,
            VisitorId = visitor.Id,
            LocationId = location.Id,
            VisitorTypeId = vt.Id,
            HostUserId = null,
            Status = status
        });
        await db.SaveChangesAsync();
    }
}
