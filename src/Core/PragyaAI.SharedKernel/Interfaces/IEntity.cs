namespace PragyaAI.SharedKernel.Interfaces;

/// <summary>
/// Represents the base contract for all domain entities.
/// </summary>
/// <typeparam name="TKey">
/// The type of the entity identifier.
/// </typeparam>
public interface IEntity<TKey>
    where TKey : notnull
{
    /// <summary>
    /// Gets the unique identifier of the entity.
    /// </summary>
    TKey Id { get; }
}