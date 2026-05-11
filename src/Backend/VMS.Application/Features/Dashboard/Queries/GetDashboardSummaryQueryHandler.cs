using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Dashboard;
using VMS.Domain.Enums;

namespace VMS.Application.Features.Dashboard.Queries;

public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    private readonly IAppDbContext _context;

    public GetDashboardSummaryQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        var visits = _context.Visits
            .AsNoTracking()
            .Where(v => v.TenantId == request.TenantId);

        var currentOnSite = await visits
            .CountAsync(v => v.Status == VisitStatus.CheckedIn, cancellationToken);

        var expectedToday = await visits
            .CountAsync(v => v.ExpectedArrival >= today && v.ExpectedArrival < tomorrow
                             && (v.Status == VisitStatus.Invited || v.Status == VisitStatus.PreRegistered),
                         cancellationToken);

        var checkedInToday = await visits
            .CountAsync(v => v.CheckInTime >= today && v.CheckInTime < tomorrow, cancellationToken);

        var checkedOutToday = await visits
            .CountAsync(v => v.CheckOutTime >= today && v.CheckOutTime < tomorrow, cancellationToken);

        var activeAlerts = await _context.SecurityAlerts
            .AsNoTracking()
            .CountAsync(a => a.TenantId == request.TenantId && !a.IsResolved, cancellationToken);

        var pendingDeliveries = await _context.Deliveries
            .AsNoTracking()
            .CountAsync(d => d.TenantId == request.TenantId
                             && (d.Status == DeliveryStatus.Logged || d.Status == DeliveryStatus.NotifiedRecipient),
                         cancellationToken);

        return new DashboardSummaryDto(
            currentOnSite, expectedToday, checkedInToday,
            checkedOutToday, activeAlerts, pendingDeliveries);
    }
}
