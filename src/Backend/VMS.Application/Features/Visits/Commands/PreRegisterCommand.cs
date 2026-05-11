using MediatR;
using VMS.Application.DTOs.Visits;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Commands;

public record PreRegisterCommand(
    string InvitationToken,
    string? VisitorPhone,
    string? VisitorCompany,
    string? CustomFieldValues) : IRequest<Result<VisitDto>>;
