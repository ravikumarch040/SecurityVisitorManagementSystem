using MediatR;
using VMS.Application.DTOs.VisitorTypes;

namespace VMS.Application.Features.VisitorTypes.Queries;

public record GetWorkflowStepsQuery(Guid VisitorTypeId) : IRequest<List<WorkflowStepDto>>;
