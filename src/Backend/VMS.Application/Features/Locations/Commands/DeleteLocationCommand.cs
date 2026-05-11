using MediatR;
using VMS.SharedKernel;

namespace VMS.Application.Features.Locations.Commands;

public record DeleteLocationCommand(Guid LocationId) : IRequest<Result>;
