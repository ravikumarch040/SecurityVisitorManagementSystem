using MediatR;
using VMS.Application.DTOs.Visits;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Queries;

public record GetVisitByTokenQuery(string InvitationToken) : IRequest<Result<VisitDto>>;
