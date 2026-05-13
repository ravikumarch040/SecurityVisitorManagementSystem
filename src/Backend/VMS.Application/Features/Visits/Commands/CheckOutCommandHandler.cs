using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Visits;
using VMS.Domain.Entities;
using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Commands;

public class CheckOutCommandHandler : IRequestHandler<CheckOutCommand, Result<VisitDto>>
{
    private readonly IAppDbContext _context;

    public CheckOutCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<VisitDto>> Handle(CheckOutCommand request, CancellationToken cancellationToken)
    {
        var visit = await _context.Visits
            .IgnoreQueryFilters()
            .Include(v => v.Visitor)
            .Include(v => v.Location)
            .Include(v => v.VisitorType)
            .Include(v => v.Host)
            .FirstOrDefaultAsync(v => v.Id == request.VisitId, cancellationToken);

        if (visit == null)
            return Result.Failure<VisitDto>("Visit not found.");

        if (visit.Status != VisitStatus.CheckedIn)
            return Result.Failure<VisitDto>($"Visit cannot be checked out. Current status: {visit.Status}");

        visit.Status = VisitStatus.CheckedOut;
        visit.CheckOutTime = DateTime.UtcNow;

        _context.VisitLogs.Add(new VisitLog
        {
            TenantId = visit.TenantId,
            VisitId = visit.Id,
            Action = "CheckedOut",
            Details = "Manual check-out",
            Timestamp = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new VisitDto(
            visit.Id, visit.VisitorId, visit.Visitor.FullName,
            visit.Visitor.Company, null, visit.LocationId,
            visit.Location.Name, visit.VisitorType.Name,
            visit.Host?.FullName, visit.Status, visit.Purpose,
            visit.ExpectedArrival, visit.CheckInTime, visit.CheckOutTime));
    }
}
