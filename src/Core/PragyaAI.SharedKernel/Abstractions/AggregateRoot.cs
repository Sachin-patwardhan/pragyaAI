using PragyaAI.SharedKernel.DomainEvents;
using PragyaAI.SharedKernel.Interfaces;

namespace PragyaAI.SharedKernel.Abstractions;

public abstract class AggregateRoot<TKey> : AuditableEntity<TKey>, IAggregateRoot
    where TKey : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];
    protected AggregateRoot(TKey id)
        : base(id)
    {
    }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

}