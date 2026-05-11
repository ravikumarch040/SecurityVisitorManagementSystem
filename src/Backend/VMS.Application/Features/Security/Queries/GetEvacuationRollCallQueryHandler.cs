using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Visits;
using VMS.Domain.Enums;

namespace VMS.Application.Features.Security.Queries;

public class GetEvacuationRollCallQueryHandler : IRequestHandler<GetEvacuationRollCallQuery, List<VisitDto>>
{
    private readonly IAppDbContext _context;

    public GetEvacuationRollCallQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<VisitDto>> Handle(GetEvacuationRollCallQuery request, CancellationToken cancellationToken)
    {
        return await _context.Visits
            .AsNoTracking()
            .Include(v => v.Visitor)
            .Include(v => v.Location)
            .Include(v => v.VisitorType)
            .Include(v => v.Host)
            .Where(v => v.LocationId == request.LocationId && v.Status == VisitStatus.CheckedIn)
            .OrderBy(v => v.Visitor.LastName)
            .Select(v => new VisitDto(
                v.Id,
                v.VisitorId,
                v.Visitor.FirstName + " " + v.Visitor.LastName,
                v.Visitor.Company,
                v.Visitor.PhotoPath,
                v.LocationId,
                v.Location.Name,
                v.VisitorType.Name,
                v.Host != null ? v.Host.FirstName + " " + v.Host.LastName : null,
                v.Status,
                v.Purpose,
                v.ExpectedArrival,
                v.CheckInTime,
                v.CheckOutTime))
            .ToListAsync(cancellationToken);
    }
}
