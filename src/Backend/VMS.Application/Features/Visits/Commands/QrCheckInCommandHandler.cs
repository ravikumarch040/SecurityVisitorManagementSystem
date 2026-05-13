using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Visits;
using VMS.Domain.Entities;
using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Commands;

public class QrCheckInCommandHandler : IRequestHandler<QrCheckInCommand, Result<VisitDto>>
{
    private readonly IAppDbContext _context;
    private readonly IQrCodeService _qrCodeService;
    private readonly IAuditService _auditService;
    private readonly IWebhookDispatchService _webhookDispatchService;

    public QrCheckInCommandHandler(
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

    public async Task<Result<VisitDto>> Handle(QrCheckInCommand request, CancellationToken cancellationToken)
    {
        if (!_qrCodeService.ValidateVisitQrContent(request.QrContent, out var visitId))
            return Result.Failure<VisitDto>("Invalid QR code.");

        var visit = await _context.Visits
            .IgnoreQueryFilters()
            .Include(v => v.Visitor)
            .Include(v => v.Location)
            .Include(v => v.VisitorType)
            .Include(v => v.Host)
            .FirstOrDefaultAsync(v => v.Id == visitId, cancellationToken);

        if (visit == null)
            return Result.Failure<VisitDto>("Visit not found.");

        if (visit.Status != VisitStatus.Invited && visit.Status != VisitStatus.PreRegistered)
            return Result.Failure<VisitDto>($"Visit cannot be checked in. Current status: {visit.Status}");

        var entries = await _context.WatchlistEntries
            .Where(w => w.TenantId == visit.TenantId && w.IsActive
                && (w.ExpiresAt == null || w.ExpiresAt > DateTime.UtcNow))
            .ToListAsync(cancellationToken);

        var hit = WatchlistScreening.FindFirstHit(entries, visit.Visitor);

        if (hit is { IsBlocked: true })
            return Result.Failure<VisitDto>("Visitor matches a blocked watchlist entry and cannot check in.");

        if (hit != null)
        {
            _context.SecurityAlerts.Add(new SecurityAlert
            {
                TenantId = visit.TenantId,
                LocationId = visit.LocationId,
                VisitId = visit.Id,
                WatchlistEntryId = hit.Id,
                AlertType = AlertType.WatchlistHit,
                Severity = AlertSeverity.High,
                Title = "Watchlist match on check-in",
                Message = $"Matched watchlist entry {hit.FullName}",
                IsResolved = false
            });
        }

        visit.Status = VisitStatus.CheckedIn;
        visit.CheckInTime = DateTime.UtcNow;
        visit.EntryPointId = request.EntryPointId;

        _context.VisitLogs.Add(new VisitLog
        {
            TenantId = visit.TenantId,
            VisitId = visit.Id,
            Action = "CheckedIn",
            Details = "Checked in via QR code",
            Timestamp = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync("Visit.CheckedIn", nameof(Visit), visit.Id.ToString(),
            cancellationToken: cancellationToken);
        await _webhookDispatchService.DispatchAsync(visit.TenantId, "visit.checked_in",
            new { visitId = visit.Id, visitorId = visit.VisitorId, locationId = visit.LocationId },
            cancellationToken);

        return Result.Success(new VisitDto(
            visit.Id, visit.VisitorId, visit.Visitor.FullName,
            visit.Visitor.Company, null, visit.LocationId,
            visit.Location.Name, visit.VisitorType.Name,
            visit.Host?.FullName, visit.Status, visit.Purpose,
            visit.ExpectedArrival, visit.CheckInTime, visit.CheckOutTime));
    }
}
