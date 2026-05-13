using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Visits;
using VMS.Domain.Entities;
using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Commands;

public class WalkInCheckInCommandHandler : IRequestHandler<WalkInCheckInCommand, Result<VisitDto>>
{
    private readonly IAppDbContext _context;
    private readonly IQrCodeService _qrCodeService;
    private readonly IAuditService _auditService;
    private readonly IWebhookDispatchService _webhookDispatchService;

    public WalkInCheckInCommandHandler(
        IAppDbContext context,
        IQrCodeService qrCodeService,
        IAuditService auditService,
        IWebhookDispatchService webhookDispatchService)
    {
        _context = context;
        _qrCodeService = qrCodeService;
        _auditService = auditService;
        _webhookDispatchService = webhookDispatchService;
    }

    public async Task<Result<VisitDto>> Handle(WalkInCheckInCommand request, CancellationToken cancellationToken)
    {
        var location = await _context.Locations
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == request.LocationId, cancellationToken);
        if (location == null)
            return Result.Failure<VisitDto>("Location not found.");

        var tenantId = location.TenantId;

        var visitor = await _context.Visitors
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.TenantId == tenantId
                && v.FirstName == request.VisitorFirstName
                && v.LastName == request.VisitorLastName
                && v.Email == request.VisitorEmail, cancellationToken);

        if (visitor == null)
        {
            visitor = new Visitor
            {
                TenantId = tenantId,
                FirstName = request.VisitorFirstName,
                LastName = request.VisitorLastName,
                Email = request.VisitorEmail,
                Phone = request.VisitorPhone,
                Company = request.VisitorCompany
            };
            _context.Visitors.Add(visitor);
            await _context.SaveChangesAsync(cancellationToken);
        }

        var entries = await _context.WatchlistEntries
            .IgnoreQueryFilters()
            .Where(w => w.TenantId == tenantId && w.IsActive
                && (w.ExpiresAt == null || w.ExpiresAt > DateTime.UtcNow))
            .ToListAsync(cancellationToken);

        var hit = WatchlistScreening.FindFirstHit(entries, visitor);
        if (hit is { IsBlocked: true })
            return Result.Failure<VisitDto>("Visitor matches a blocked watchlist entry and cannot check in.");

        var visit = new Visit
        {
            TenantId = tenantId,
            VisitorId = visitor.Id,
            LocationId = request.LocationId,
            VisitorTypeId = request.VisitorTypeId,
            EntryPointId = request.EntryPointId,
            HostUserId = request.HostUserId,
            Status = VisitStatus.CheckedIn,
            Purpose = request.Purpose,
            CheckInTime = DateTime.UtcNow,
            IsPreRegistered = false
        };

        _context.Visits.Add(visit);
        await _context.SaveChangesAsync(cancellationToken);

        visit.QrCode = _qrCodeService.GenerateVisitQrContent(visit.Id);
        await _context.SaveChangesAsync(cancellationToken);

        if (hit != null)
        {
            _context.SecurityAlerts.Add(new SecurityAlert
            {
                TenantId = tenantId,
                LocationId = visit.LocationId,
                VisitId = visit.Id,
                WatchlistEntryId = hit.Id,
                AlertType = AlertType.WatchlistHit,
                Severity = AlertSeverity.High,
                Title = "Watchlist match on walk-in check-in",
                Message = $"Matched watchlist entry {hit.FullName}",
                IsResolved = false
            });
        }

        _context.VisitLogs.Add(new VisitLog
        {
            TenantId = visit.TenantId,
            VisitId = visit.Id,
            Action = "CheckedIn",
            Details = "Walk-in check-in",
            Timestamp = DateTime.UtcNow
        });
        await _context.SaveChangesAsync(cancellationToken);

        var visitorType = await _context.VisitorTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(vt => vt.Id == request.VisitorTypeId && vt.TenantId == tenantId, cancellationToken);

        await _auditService.LogAsync("Visit.WalkInCheckedIn", nameof(Visit), visit.Id.ToString(),
            cancellationToken: cancellationToken);
        await _webhookDispatchService.DispatchAsync(tenantId, "visit.checked_in",
            new { visitId = visit.Id, visitorId = visitor.Id, locationId = visit.LocationId, walkIn = true },
            cancellationToken);

        return Result.Success(new VisitDto(
            visit.Id, visitor.Id, visitor.FullName, visitor.Company, null,
            visit.LocationId, location.Name, visitorType?.Name ?? "",
            null, visit.Status, visit.Purpose,
            visit.ExpectedArrival, visit.CheckInTime, visit.CheckOutTime));
    }
}
