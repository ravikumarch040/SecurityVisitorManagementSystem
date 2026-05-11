using MediatR;
using VMS.Application.Common.Interfaces;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Compliance.Commands;

public class SubmitQuestionnaireResponseCommandHandler : IRequestHandler<SubmitQuestionnaireResponseCommand, Result>
{
    private readonly IAppDbContext _context;

    public SubmitQuestionnaireResponseCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(SubmitQuestionnaireResponseCommand request, CancellationToken cancellationToken)
    {
        var response = new QuestionnaireResponse
        {
            TenantId = request.TenantId,
            VisitId = request.VisitId,
            QuestionnaireId = request.QuestionnaireId,
            Responses = request.Responses,
            IsPassed = request.IsPassed
        };

        _context.QuestionnaireResponses.Add(response);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
