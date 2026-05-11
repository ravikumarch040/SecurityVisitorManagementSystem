using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.SharedKernel;

namespace VMS.Application.Features.Compliance.Commands;

public class SignDocumentCommandHandler : IRequestHandler<SignDocumentCommand, Result>
{
    private readonly IAppDbContext _context;

    public SignDocumentCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(SignDocumentCommand request, CancellationToken cancellationToken)
    {
        var visitDoc = await _context.VisitDocuments
            .FirstOrDefaultAsync(d => d.VisitId == request.VisitId && d.Id == request.DocumentId, cancellationToken);

        if (visitDoc is null)
            return Result.Failure("Document not found for this visit.");

        visitDoc.SignaturePath = request.SignaturePath;
        visitDoc.IsSigned = true;
        visitDoc.SignedAt = DateTime.UtcNow;
        visitDoc.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
