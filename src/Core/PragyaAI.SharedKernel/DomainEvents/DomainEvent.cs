namespace PragyaAI.SharedKernel.DomainEvents;

/// <summary>
/// Base class for all domain events.
/// </summary>
public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent()
    {
        Id = Guid.NewGuid();
        OccurredOnUtc = DateTime.UtcNow;
    }

    public Guid Id { get; }

    public DateTime OccurredOnUtc { get; }
}