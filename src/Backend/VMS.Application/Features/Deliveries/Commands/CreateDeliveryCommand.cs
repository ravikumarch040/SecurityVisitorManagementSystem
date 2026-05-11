using MediatR;
using VMS.Application.DTOs.Deliveries;
using VMS.SharedKernel;

namespace VMS.Application.Features.Deliveries.Commands;

public record CreateDeliveryCommand(
    Guid TenantId,
    Guid LocationId,
    string RecipientUserId,
    string? CourierName,
    string? CourierCompany,
    string DeliveryType,
    string? TrackingId,
    string? Notes) : IRequest<Result<DeliveryDto>>;
