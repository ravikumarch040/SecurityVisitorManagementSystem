using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Locations;
using VMS.SharedKernel;

namespace VMS.Application.Features.Locations.Commands;

public class UpdateLocationCommandHandler : IRequestHandler<UpdateLocationCommand, Result<LocationDto>>
{
    private readonly IAppDbContext _context;

    public UpdateLocationCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<LocationDto>> Handle(UpdateLocationCommand request, CancellationToken cancellationToken)
    {
        var location = await _context.Locations
            .Include(l => l.EntryPoints)
            .FirstOrDefaultAsync(l => l.Id == request.LocationId, cancellationToken);

        if (location == null)
            return Result.Failure<LocationDto>("Location not found.");

        location.Name = request.Name;
        location.Address = request.Address;
        location.City = request.City;
        location.State = request.State;
        location.Country = request.Country;
        location.ZipCode = request.ZipCode;
        location.PhoneNumber = request.PhoneNumber;
        location.TimeZone = request.TimeZone;
        location.DefaultLanguage = request.DefaultLanguage ?? "en";

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new LocationDto(
            location.Id, location.Name, location.Address,
            location.City, location.State, location.Country,
            location.ZipCode, location.PhoneNumber, location.TimeZone,
            location.IsActive, location.DefaultLanguage,
            location.EntryPoints.Count));
    }
}
