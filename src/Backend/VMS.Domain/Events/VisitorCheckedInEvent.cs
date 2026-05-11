using VMS.SharedKernel;

namespace VMS.Domain.Events;

public class VisitorCheckedInEvent : IDomainEvent
{
    public Guid VisitId { get; }
    public Guid VisitorId { get; }
    public Guid LocationId { get; }
    public string? HostUserId { get; }
    public DateTime OccurredOn { get; } = DateTime.UtcNow;

    public VisitorCheckedInEvent(Guid visitId, Guid visitorId, Guid locationId, string? hostUserId)
    {
        VisitId = visitId;
        VisitorId = visitorId;
        LocationId = locationId;
        HostUserId = hostUserId;
    }
}
