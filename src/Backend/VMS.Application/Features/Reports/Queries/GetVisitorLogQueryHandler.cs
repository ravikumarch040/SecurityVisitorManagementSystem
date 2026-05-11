using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Reports;

namespace VMS.Application.Features.Reports.Queries;

public class GetVisitorLogQueryHandler : IRequestHandler<GetVisitorLogQuery, List<VisitorLogDto>>
{
    private readonly IAppDbContext _context;

    public GetVisitorLogQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<VisitorLogDto>> Handle(GetVisitorLogQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Visits
            .AsNoTracking()
            .Include(v => v.Visitor)
            .Include(v => v.Location)
            .Include(v => v.VisitorType)
            .Include(v => v.Host)
            .Where(v => v.TenantId == request.TenantId);

        if (request.LocationId.HasValue)
            query = query.Where(v => v.LocationId == request.LocationId.Value);

        if (request.From.HasValue)
            query = query.Where(v => v.CreatedAt >= request.From.Value);

        if (request.To.HasValue)
            query = query.Where(v => v.CreatedAt <= request.To.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLower();
            query = query.Where(v =>
                v.Visitor.FirstName.ToLower().Contains(search) ||
                v.Visitor.LastName.ToLower().Contains(search) ||
                (v.Visitor.Company != null && v.Visitor.Company.ToLower().Contains(search)));
        }

        return await query
            .OrderByDescending(v => v.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(v => new VisitorLogDto(
                v.Id,
                v.Visitor.FirstName + " " + v.Visitor.LastName,
                v.Visitor.Company,
                v.Location.Name,
                v.VisitorType.Name,
                v.Host != null ? v.Host.FirstName + " " + v.Host.LastName : null,
                v.Status,
                v.CheckInTime,
                v.CheckOutTime,
                v.Purpose))
            .ToListAsync(cancellationToken);
    }
}
