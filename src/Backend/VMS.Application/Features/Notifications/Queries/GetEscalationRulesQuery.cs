using MediatR;
using VMS.Application.DTOs.Notifications;

namespace VMS.Application.Features.Notifications.Queries;

public record GetEscalationRulesQuery(Guid LocationId) : IRequest<List<EscalationRuleDto>>;
