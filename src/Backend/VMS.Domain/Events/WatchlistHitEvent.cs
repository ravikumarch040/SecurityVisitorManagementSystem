using VMS.SharedKernel;

namespace VMS.Domain.Events;

public class WatchlistHitEvent : IDomainEvent
{
    public Guid VisitorId { get; }
    public Guid WatchlistEntryId { get; }
    public Guid LocationId { get; }
    public DateTime OccurredOn { get; } = DateTime.UtcNow;

    public WatchlistHitEvent(Guid visitorId, Guid watchlistEntryId, Guid locationId)
    {
        VisitorId = visitorId;
        WatchlistEntryId = watchlistEntryId;
        LocationId = locationId;
    }
}
