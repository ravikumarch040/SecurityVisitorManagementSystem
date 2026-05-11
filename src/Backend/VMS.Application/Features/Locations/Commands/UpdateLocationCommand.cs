using MediatR;
using VMS.Application.DTOs.Locations;
using VMS.SharedKernel;

namespace VMS.Application.Features.Locations.Commands;

public record UpdateLocationCommand(
    Guid LocationId,
    string Name,
    string? Address,
    string? City,
    string? State,
    string? Country,
    string? ZipCode,
    string? PhoneNumber,
    string? TimeZone,
    string? DefaultLanguage) : IRequest<Result<LocationDto>>;
