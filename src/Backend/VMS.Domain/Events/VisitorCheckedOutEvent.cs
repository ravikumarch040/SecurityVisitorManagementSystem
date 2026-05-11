using VMS.SharedKernel;

namespace VMS.Domain.Events;

public class VisitorCheckedOutEvent : IDomainEvent
{
    public Guid VisitId { get; }
    public DateTime OccurredOn { get; } = DateTime.UtcNow;

    public VisitorCheckedOutEvent(Guid visitId)
    {
        VisitId = visitId;
    }
}
