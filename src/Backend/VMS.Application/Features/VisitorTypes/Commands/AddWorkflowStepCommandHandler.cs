using MediatR;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.VisitorTypes;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.VisitorTypes.Commands;

public class AddWorkflowStepCommandHandler : IRequestHandler<AddWorkflowStepCommand, Result<WorkflowStepDto>>
{
    private readonly IAppDbContext _context;

    public AddWorkflowStepCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<WorkflowStepDto>> Handle(AddWorkflowStepCommand request, CancellationToken cancellationToken)
    {
        var step = new WorkflowStep
        {
            TenantId = request.TenantId,
            VisitorTypeId = request.VisitorTypeId,
            StepType = request.StepType,
            Name = request.Name,
            Description = request.Description,
            SortOrder = request.SortOrder,
            IsRequired = request.IsRequired,
            Configuration = request.Configuration
        };

        _context.WorkflowSteps.Add(step);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new WorkflowStepDto(
            step.Id, step.StepType, step.Name,
            step.Description, step.SortOrder,
            step.IsRequired, step.Configuration));
    }
}
