using MediatR;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Security;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Compliance.Commands;

public class CreateQuestionnaireCommandHandler : IRequestHandler<CreateQuestionnaireCommand, Result<QuestionnaireDto>>
{
    private readonly IAppDbContext _context;

    public CreateQuestionnaireCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<QuestionnaireDto>> Handle(CreateQuestionnaireCommand request, CancellationToken cancellationToken)
    {
        var questionnaire = new Questionnaire
        {
            TenantId = request.TenantId,
            LocationId = request.LocationId,
            Title = request.Title,
            Description = request.Description,
            Questions = request.Questions
        };

        _context.Questionnaires.Add(questionnaire);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new QuestionnaireDto(
            questionnaire.Id, questionnaire.LocationId, questionnaire.Title,
            questionnaire.Description, questionnaire.Questions, questionnaire.IsActive));
    }
}
