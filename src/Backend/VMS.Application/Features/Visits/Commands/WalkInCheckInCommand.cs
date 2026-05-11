using MediatR;
using VMS.Application.DTOs.Visits;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Commands;

public record WalkInCheckInCommand(
    Guid TenantId,
    string VisitorFirstName,
    string VisitorLastName,
    string? VisitorEmail,
    string? VisitorPhone,
    string? VisitorCompany,
    Guid LocationId,
    Guid VisitorTypeId,
    Guid? EntryPointId,
    string? HostUserId,
    string? Purpose) : IRequest<Result<VisitDto>>;
