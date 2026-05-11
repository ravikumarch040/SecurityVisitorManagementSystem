using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class Delivery : TenantEntity
{
    public Guid LocationId { get; set; }
    public string RecipientUserId { get; set; } = string.Empty;
    public string? CourierName { get; set; }
    public string? CourierCompany { get; set; }
    public string DeliveryType { get; set; } = "Package";
    public string? TrackingId { get; set; }
    public string? Notes { get; set; }
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Logged;
    public DateTime? PickedUpAt { get; set; }
    public string? PickedUpBy { get; set; }
    public string? PickupSignaturePath { get; set; }

    public Location Location { get; set; } = null!;
    public AppUser Recipient { get; set; } = null!;
}
