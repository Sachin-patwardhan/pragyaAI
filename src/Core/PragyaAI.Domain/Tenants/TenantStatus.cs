namespace PragyaAI.Domain.Tenants;

/// <summary>
/// Represents the operational status of a tenant.
/// </summary>
public enum TenantStatus
{
    /// <summary>
    /// Unknown tenant status.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// Tenant has been created but is not yet active.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Tenant is active and can access the platform.
    /// </summary>
    Active = 2,

    /// <summary>
    /// Tenant has been temporarily suspended.
    /// </summary>
    Suspended = 3,

    /// <summary>
    /// Tenant has been permanently deactivated.
    /// </summary>
    Inactive = 4
}