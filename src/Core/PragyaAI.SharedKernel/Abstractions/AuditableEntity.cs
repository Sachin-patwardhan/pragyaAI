using PragyaAI.SharedKernel.Interfaces;

namespace PragyaAI.SharedKernel.Abstractions;

/// <summary>
/// Represents an auditable entity.
/// </summary>
/// <typeparam name="TKey">The entity identifier type.</typeparam>
public abstract class AuditableEntity<TKey> : Entity<TKey>, IAuditableEntity
    where TKey : notnull
{
    protected AuditableEntity(TKey id)
        : base(id)
    {
        CreatedOnUtc = DateTime.UtcNow;
    }

    public DateTime CreatedOnUtc { get; protected set; }

    public DateTime? ModifiedOnUtc { get; protected set; }

    protected void SetModified()
    {
        ModifiedOnUtc = DateTime.UtcNow;
    }
}