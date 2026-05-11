using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Visits;
using VMS.Domain.Enums;

namespace VMS.Application.Features.Visits.Queries;

public class GetCurrentVisitorsQueryHandler : IRequestHandler<GetCurrentVisitorsQuery, List<VisitDto>>
{
    private readonly IAppDbContext _context;

    public GetCurrentVisitorsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<VisitDto>> Handle(GetCurrentVisitorsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Visits
            .AsNoTracking()
            .Include(v => v.Visitor)
            .Include(v => v.Location)
            .Include(v => v.VisitorType)
            .Include(v => v.Host)
            .Where(v => v.Status == VisitStatus.CheckedIn);

        if (request.LocationId.HasValue)
            query = query.Where(v => v.LocationId == request.LocationId.Value);

        return await query
            .OrderByDescending(v => v.CheckInTime)
            .Select(v => new VisitDto(
                v.Id, v.VisitorId, v.Visitor.FirstName + " " + v.Visitor.LastName,
                v.Visitor.Company, v.Visitor.PhotoPath != null ? "/api/files/" + v.Visitor.PhotoPath : null,
                v.LocationId, v.Location.Name, v.VisitorType.Name,
                v.Host != null ? v.Host.FirstName + " " + v.Host.LastName : null,
                v.Status, v.Purpose, v.ExpectedArrival,
                v.CheckInTime, v.CheckOutTime))
            .ToListAsync(cancellationToken);
    }
}
