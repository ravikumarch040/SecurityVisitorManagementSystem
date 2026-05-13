using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Visits;
using VMS.Domain.Entities;
using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Commands;

public class CreateVisitInvitationCommandHandler : IRequestHandler<CreateVisitInvitationCommand, Result<VisitDto>>
{
    private readonly IAppDbContext _context;
    private readonly IQrCodeService _qrCodeService;
    private readonly IEmailService _emailService;
    private readonly IAuditService _auditService;
    private readonly IWebhookDispatchService _webhookDispatchService;

    public CreateVisitInvitationCommandHandler(
        IAppDbContext context,
        IQrCodeService qrCodeService,
        IEmailService emailService,
        IAuditService auditService,
        IWebhookDispatchService webhookDispatchService)
    {
        _context = context;
        _qrCodeService = qrCodeService;
        _emailService = emailService;
        _auditService = auditService;
        _webhookDispatchService = webhookDispatchService;
    }

    public async Task<Result<VisitDto>> Handle(CreateVisitInvitationCommand request, CancellationToken cancellationToken)
    {
        var visitor = await _context.Visitors
            .FirstOrDefaultAsync(v => v.TenantId == request.TenantId && v.Email == request.VisitorEmail, cancellationToken);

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

        var invitationToken = Guid.NewGuid().ToString("N");

        var visit = new Visit
        {
            TenantId = request.TenantId,
            VisitorId = visitor.Id,
            LocationId = request.LocationId,
            VisitorTypeId = request.VisitorTypeId,
            HostUserId = request.HostUserId,
            Status = VisitStatus.Invited,
            Purpose = request.Purpose,
            ExpectedArrival = request.ExpectedArrival,
            ExpectedDeparture = request.ExpectedDeparture,
            InvitationToken = invitationToken,
            QrCode = _qrCodeService.GenerateVisitQrContent(Guid.NewGuid())
        };

        _context.Visits.Add(visit);
        await _context.SaveChangesAsync(cancellationToken);

        visit.QrCode = _qrCodeService.GenerateVisitQrContent(visit.Id);
        await _context.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrEmpty(request.VisitorEmail))
        {
            try
            {
                await _emailService.SendEmailAsync(
                    request.VisitorEmail,
                    "You're Invited - Visit Confirmation",
                    $"<h2>Visit Invitation</h2><p>You have been invited to visit. Your invitation token is: <strong>{invitationToken}</strong></p><p>Expected arrival: {request.ExpectedArrival:f}</p>",
                    cancellationToken);
            }
            catch { /* Log but don't fail the invitation */ }
        }

        var location = await _context.Locations.FindAsync(new object[] { request.LocationId }, cancellationToken);
        var visitorType = await _context.VisitorTypes.FindAsync(new object[] { request.VisitorTypeId }, cancellationToken);

        await _auditService.LogAsync("Visit.Invited", nameof(Visit), visit.Id.ToString(), cancellationToken: cancellationToken);
        await _webhookDispatchService.DispatchAsync(request.TenantId, "visit.invited",
            new { visitId = visit.Id, visitorId = visitor.Id, locationId = visit.LocationId },
            cancellationToken);

        return Result.Success(new VisitDto(
            visit.Id, visitor.Id, visitor.FullName, visitor.Company, null,
            visit.LocationId, location?.Name ?? "", visitorType?.Name ?? "",
            null, visit.Status, visit.Purpose,
            visit.ExpectedArrival, visit.CheckInTime, visit.CheckOutTime));
    }
}
