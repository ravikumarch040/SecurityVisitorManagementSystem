using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.SharedKernel;

namespace VMS.Application.Features.Security.Commands;

public class ResolveAlertCommandHandler : IRequestHandler<ResolveAlertCommand, Result>
{
    private readonly IAppDbContext _context;

    public ResolveAlertCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(ResolveAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = await _context.SecurityAlerts
            .FirstOrDefaultAsync(a => a.Id == request.AlertId, cancellationToken);

        if (alert is null)
            return Result.Failure("Alert not found.");

        alert.IsResolved = true;
        alert.ResolvedBy = request.ResolvedBy;
        alert.ResolvedAt = DateTime.UtcNow;
        alert.ResolutionNotes = request.Notes;
        alert.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
