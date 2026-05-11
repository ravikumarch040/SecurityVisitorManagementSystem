using MediatR;
using VMS.Application.DTOs.Security;
using VMS.SharedKernel;

namespace VMS.Application.Features.Compliance.Commands;

public record CreateQuestionnaireCommand(
    Guid TenantId,
    Guid LocationId,
    string Title,
    string? Description,
    string Questions) : IRequest<Result<QuestionnaireDto>>;
