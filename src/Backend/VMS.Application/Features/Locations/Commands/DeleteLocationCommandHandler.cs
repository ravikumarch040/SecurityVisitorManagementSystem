using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.SharedKernel;

namespace VMS.Application.Features.Locations.Commands;

public class DeleteLocationCommandHandler : IRequestHandler<DeleteLocationCommand, Result>
{
    private readonly IAppDbContext _context;

    public DeleteLocationCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(DeleteLocationCommand request, CancellationToken cancellationToken)
    {
        var location = await _context.Locations
            .FirstOrDefaultAsync(l => l.Id == request.LocationId, cancellationToken);

        if (location == null)
            return Result.Failure("Location not found.");

        location.IsActive = false;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
