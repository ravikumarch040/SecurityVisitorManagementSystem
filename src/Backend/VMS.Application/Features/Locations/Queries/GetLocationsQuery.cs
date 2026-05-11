using MediatR;
using VMS.Application.DTOs.Locations;

namespace VMS.Application.Features.Locations.Queries;

public record GetLocationsQuery(Guid TenantId) : IRequest<List<LocationDto>>;
