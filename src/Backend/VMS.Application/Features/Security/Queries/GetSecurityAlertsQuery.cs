using MediatR;
using VMS.Application.DTOs.Security;

namespace VMS.Application.Features.Security.Queries;

public record GetSecurityAlertsQuery(Guid TenantId, bool? IsResolved = null) : IRequest<List<SecurityAlertDto>>;
