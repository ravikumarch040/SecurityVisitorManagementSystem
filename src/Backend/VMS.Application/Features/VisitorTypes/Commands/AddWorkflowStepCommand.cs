using MediatR;
using VMS.Application.DTOs.VisitorTypes;
using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Application.Features.VisitorTypes.Commands;

public record AddWorkflowStepCommand(
    Guid TenantId,
    Guid VisitorTypeId,
    WorkflowStepType StepType,
    string Name,
    string? Description,
    int SortOrder,
    bool IsRequired,
    string? Configuration) : IRequest<Result<WorkflowStepDto>>;
