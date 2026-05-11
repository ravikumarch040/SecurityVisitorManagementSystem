using MediatR;
using VMS.Application.DTOs.Visits;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Commands;

public record CreateVisitInvitationCommand(
    Guid TenantId,
    string HostUserId,
    string VisitorFirstName,
    string VisitorLastName,
    string? VisitorEmail,
    string? VisitorPhone,
    string? VisitorCompany,
    Guid LocationId,
    Guid VisitorTypeId,
    string? Purpose,
    DateTime ExpectedArrival,
    DateTime? ExpectedDeparture) : IRequest<Result<VisitDto>>;
