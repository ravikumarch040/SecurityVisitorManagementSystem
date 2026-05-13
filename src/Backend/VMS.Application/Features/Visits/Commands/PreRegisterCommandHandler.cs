using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Visits;
using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Commands;

public class PreRegisterCommandHandler : IRequestHandler<PreRegisterCommand, Result<VisitDto>>
{
    private readonly IAppDbContext _context;

    public PreRegisterCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<VisitDto>> Handle(PreRegisterCommand request, CancellationToken cancellationToken)
    {
        var visit = await _context.Visits
            .IgnoreQueryFilters()
            .Include(v => v.Visitor)
            .Include(v => v.Location)
            .Include(v => v.VisitorType)
            .Include(v => v.Host)
            .FirstOrDefaultAsync(v => v.InvitationToken == request.InvitationToken, cancellationToken);

        if (visit == null)
            return Result.Failure<VisitDto>("Invalid invitation token.");

        if (visit.Status != VisitStatus.Invited)
            return Result.Failure<VisitDto>("This invitation has already been used.");

        visit.Status = VisitStatus.PreRegistered;
        visit.IsPreRegistered = true;
        visit.CustomFieldValues = request.CustomFieldValues;

        if (!string.IsNullOrEmpty(request.VisitorPhone))
            visit.Visitor.Phone = request.VisitorPhone;
        if (!string.IsNullOrEmpty(request.VisitorCompany))
            visit.Visitor.Company = request.VisitorCompany;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new VisitDto(
            visit.Id, visit.VisitorId, visit.Visitor.FullName,
            visit.Visitor.Company, null, visit.LocationId,
            visit.Location.Name, visit.VisitorType.Name,
            visit.Host?.FullName, visit.Status, visit.Purpose,
            visit.ExpectedArrival, visit.CheckInTime, visit.CheckOutTime));
    }
}
