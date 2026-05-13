using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Visits;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Queries;

public class GetVisitByTokenQueryHandler : IRequestHandler<GetVisitByTokenQuery, Result<VisitDto>>
{
    private readonly IAppDbContext _context;

    public GetVisitByTokenQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<VisitDto>> Handle(GetVisitByTokenQuery request, CancellationToken cancellationToken)
    {
        var visit = await _context.Visits
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(v => v.Visitor)
            .Include(v => v.Location)
            .Include(v => v.VisitorType)
            .Include(v => v.Host)
            .FirstOrDefaultAsync(v => v.InvitationToken == request.InvitationToken, cancellationToken);

        if (visit == null)
            return Result.Failure<VisitDto>("Visit not found.");

        return Result.Success(new VisitDto(
            visit.Id, visit.VisitorId, visit.Visitor.FullName,
            visit.Visitor.Company, null, visit.LocationId,
            visit.Location.Name, visit.VisitorType.Name,
            visit.Host?.FullName, visit.Status, visit.Purpose,
            visit.ExpectedArrival, visit.CheckInTime, visit.CheckOutTime));
    }
}
