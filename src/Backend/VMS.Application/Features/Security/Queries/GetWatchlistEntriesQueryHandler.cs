using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Security;

namespace VMS.Application.Features.Security.Queries;

public class GetWatchlistEntriesQueryHandler : IRequestHandler<GetWatchlistEntriesQuery, List<WatchlistEntryDto>>
{
    private readonly IAppDbContext _context;

    public GetWatchlistEntriesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<WatchlistEntryDto>> Handle(GetWatchlistEntriesQuery request, CancellationToken cancellationToken)
    {
        return await _context.WatchlistEntries
            .AsNoTracking()
            .Where(w => w.TenantId == request.TenantId && w.IsActive)
            .Select(w => new WatchlistEntryDto(
                w.Id, w.FullName, w.Email, w.Phone, w.IdNumber,
                w.Company, w.Reason, w.Notes, w.IsBlocked,
                w.IsActive, w.ExpiresAt, w.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
