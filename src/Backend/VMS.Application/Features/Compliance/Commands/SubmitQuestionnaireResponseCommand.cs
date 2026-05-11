using MediatR;
using VMS.SharedKernel;

namespace VMS.Application.Features.Compliance.Commands;

public record SubmitQuestionnaireResponseCommand(
    Guid TenantId,
    Guid VisitId,
    Guid QuestionnaireId,
    string Responses,
    bool IsPassed) : IRequest<Result>;
