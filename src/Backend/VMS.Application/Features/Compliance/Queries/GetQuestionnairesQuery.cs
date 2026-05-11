using MediatR;
using VMS.Application.DTOs.Security;

namespace VMS.Application.Features.Compliance.Queries;

public record GetQuestionnairesQuery(Guid LocationId) : IRequest<List<QuestionnaireDto>>;
