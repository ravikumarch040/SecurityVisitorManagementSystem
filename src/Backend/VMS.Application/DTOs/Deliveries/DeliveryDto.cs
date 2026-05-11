using VMS.Domain.Enums;

namespace VMS.Application.DTOs.Deliveries;

public record DeliveryDto(
    Guid Id,
    Guid LocationId,
    string RecipientUserId,
    string RecipientName,
    string? CourierName,
    string? CourierCompany,
    string DeliveryType,
    string? TrackingId,
    string? Notes,
    DeliveryStatus Status,
    DateTime? PickedUpAt,
    string? PickedUpBy,
    string? PickupSignaturePath,
    DateTime CreatedAt);
