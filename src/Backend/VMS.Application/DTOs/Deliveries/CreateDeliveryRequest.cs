namespace VMS.Application.DTOs.Deliveries;

public record CreateDeliveryRequest(
    Guid LocationId,
    string RecipientUserId,
    string? CourierName,
    string? CourierCompany,
    string DeliveryType,
    string? TrackingId,
    string? Notes);
