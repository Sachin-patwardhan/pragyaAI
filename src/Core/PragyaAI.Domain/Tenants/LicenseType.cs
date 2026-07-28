namespace PragyaAI.Domain.Tenants;

/// <summary>
/// Represents the license assigned to a tenant.
/// </summary>
public enum LicenseType
{
    /// <summary>
    /// Unknown license.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// Trial license.
    /// </summary>
    Trial = 1,

    /// <summary>
    /// Starter edition.
    /// </summary>
    Starter = 2,

    /// <summary>
    /// Professional edition.
    /// </summary>
    Professional = 3,

    /// <summary>
    /// Enterprise edition.
    /// </summary>
    Enterprise = 4
}