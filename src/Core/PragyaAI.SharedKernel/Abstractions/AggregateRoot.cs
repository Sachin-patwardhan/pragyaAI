using PragyaAI.SharedKernel.Interfaces;

namespace PragyaAI.SharedKernel.Abstractions;

public abstract class AggregateRoot<TKey> : AuditableEntity<TKey>, IAggregateRoot
    where TKey : notnull
{
    protected AggregateRoot(TKey id)
        : base(id)
    {
    }
}