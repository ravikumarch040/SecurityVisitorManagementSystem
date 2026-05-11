using MediatR;
using VMS.Application.DTOs.Deliveries;
using VMS.SharedKernel;

namespace VMS.Application.Features.Deliveries.Commands;

public record ConfirmPickupCommand(Guid DeliveryId, string PickedUpBy) : IRequest<Result<DeliveryDto>>;
