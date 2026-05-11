using MediatR;
using Microsoft.EntityFrameworkCore;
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

    public WalkInCheckInCommandHandler(IAppDbContext context, IQrCodeService qrCodeService)
    {
        _context = context;
        _qrCodeService = qrCodeService;
    }

    public async Task<Result<VisitDto>> Handle(WalkInCheckInCommand request, CancellationToken cancellationToken)
    {
        var visitor = await _context.Visitors
            .FirstOrDefaultAsync(v => v.TenantId == request.TenantId
                && v.FirstName == request.VisitorFirstName
                && v.LastName == request.VisitorLastName
                && v.Email == request.VisitorEmail, cancellationToken);

        if (visitor == null)
        {
            visitor = new Visitor
            {
                TenantId = request.TenantId,
                FirstName = request.VisitorFirstName,
                LastName = request.VisitorLastName,
                Email = request.VisitorEmail,
                Phone = request.VisitorPhone,
                Company = request.VisitorCompany
            };
            _context.Visitors.Add(visitor);
            await _context.SaveChangesAsync(cancellationToken);
        }

        var visit = new Visit
        {
            TenantId = request.TenantId,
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

        _context.VisitLogs.Add(new VisitLog
        {
            TenantId = visit.TenantId,
            VisitId = visit.Id,
            Action = "CheckedIn",
            Details = "Walk-in check-in",
            Timestamp = DateTime.UtcNow
        });
        await _context.SaveChangesAsync(cancellationToken);

        var location = await _context.Locations.FindAsync(new object[] { request.LocationId }, cancellationToken);
        var visitorType = await _context.VisitorTypes.FindAsync(new object[] { request.VisitorTypeId }, cancellationToken);

        return Result.Success(new VisitDto(
            visit.Id, visitor.Id, visitor.FullName, visitor.Company, null,
            visit.LocationId, location?.Name ?? "", visitorType?.Name ?? "",
            null, visit.Status, visit.Purpose,
            visit.ExpectedArrival, visit.CheckInTime, visit.CheckOutTime));
    }
}
