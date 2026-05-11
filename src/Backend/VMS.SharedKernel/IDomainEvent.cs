namespace VMS.SharedKernel;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
