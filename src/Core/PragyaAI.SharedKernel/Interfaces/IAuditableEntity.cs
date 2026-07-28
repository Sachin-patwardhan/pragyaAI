namespace PragyaAI.SharedKernel.Interfaces;

/// <summary>
/// Represents an auditable entity.
/// </summary>
public interface IAuditableEntity
{
    DateTime CreatedOnUtc { get; }

    DateTime? ModifiedOnUtc { get; }
}