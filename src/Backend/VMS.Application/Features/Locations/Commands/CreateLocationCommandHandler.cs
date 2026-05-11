using MediatR;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Locations;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Locations.Commands;

public class CreateLocationCommandHandler : IRequestHandler<CreateLocationCommand, Result<LocationDto>>
{
    private readonly IAppDbContext _context;

    public CreateLocationCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<LocationDto>> Handle(CreateLocationCommand request, CancellationToken cancellationToken)
    {
        var location = new Location
        {
            TenantId = request.TenantId,
            Name = request.Name,
            Address = request.Address,
            City = request.City,
            State = request.State,
            Country = request.Country,
            ZipCode = request.ZipCode,
            PhoneNumber = request.PhoneNumber,
            TimeZone = request.TimeZone,
            DefaultLanguage = request.DefaultLanguage ?? "en"
        };

        _context.Locations.Add(location);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new LocationDto(
            location.Id,
            location.Name,
            location.Address,
            location.City,
            location.State,
            location.Country,
            location.ZipCode,
            location.PhoneNumber,
            location.TimeZone,
            location.IsActive,
            location.DefaultLanguage,
            0));
    }
}
