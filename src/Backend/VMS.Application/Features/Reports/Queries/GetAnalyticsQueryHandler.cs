using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Reports;

namespace VMS.Application.Features.Reports.Queries;

public class GetAnalyticsQueryHandler : IRequestHandler<GetAnalyticsQuery, AnalyticsDto>
{
    private readonly IAppDbContext _context;

    public GetAnalyticsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<AnalyticsDto> Handle(GetAnalyticsQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var thisMonthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var lastMonthStart = thisMonthStart.AddMonths(-1);

        var baseQuery = _context.Visits
            .AsNoTracking()
            .Where(v => v.TenantId == request.TenantId);

        if (request.LocationId.HasValue)
            baseQuery = baseQuery.Where(v => v.LocationId == request.LocationId.Value);

        var totalThisMonth = await baseQuery
            .CountAsync(v => v.CreatedAt >= thisMonthStart, cancellationToken);

        var totalLastMonth = await baseQuery
            .CountAsync(v => v.CreatedAt >= lastMonthStart && v.CreatedAt < thisMonthStart, cancellationToken);

        var completedVisits = await baseQuery
            .Where(v => v.CheckInTime != null && v.CheckOutTime != null)
            .Select(v => new { v.CheckInTime, v.CheckOutTime })
            .ToListAsync(cancellationToken);

        var avgDuration = completedVisits.Count > 0
            ? completedVisits.Average(v => (v.CheckOutTime!.Value - v.CheckInTime!.Value).TotalMinutes)
            : 0;

        var visitsByType = await baseQuery
            .Where(v => v.CreatedAt >= thisMonthStart)
            .GroupBy(v => v.VisitorType.Name)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Type, x => x.Count, cancellationToken);

        var visitsByDay = await baseQuery
            .Where(v => v.CreatedAt >= thisMonthStart)
            .GroupBy(v => v.CreatedAt.DayOfWeek)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Day.ToString(), x => x.Count, cancellationToken);

        var topHosts = await baseQuery
            .Where(v => v.CreatedAt >= thisMonthStart && v.Host != null)
            .GroupBy(v => new { v.Host!.FirstName, v.Host.LastName })
            .OrderByDescending(g => g.Count())
            .Take(10)
            .Select(g => new TopHostDto(g.Key.FirstName + " " + g.Key.LastName, g.Count()))
            .ToListAsync(cancellationToken);

        return new AnalyticsDto(
            totalThisMonth, totalLastMonth, avgDuration,
            visitsByType, visitsByDay, topHosts);
    }
}
