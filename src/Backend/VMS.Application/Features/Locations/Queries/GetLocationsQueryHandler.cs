using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Locations;

namespace VMS.Application.Features.Locations.Queries;

public class GetLocationsQueryHandler : IRequestHandler<GetLocationsQuery, List<LocationDto>>
{
    private readonly IAppDbContext _context;

    public GetLocationsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LocationDto>> Handle(GetLocationsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Locations
            .AsNoTracking()
            .Where(l => l.TenantId == request.TenantId)
            .Select(l => new LocationDto(
                l.Id,
                l.Name,
                l.Address,
                l.City,
                l.State,
                l.Country,
                l.ZipCode,
                l.PhoneNumber,
                l.TimeZone,
                l.IsActive,
                l.DefaultLanguage,
                l.EntryPoints.Count))
            .ToListAsync(cancellationToken);
    }
}
