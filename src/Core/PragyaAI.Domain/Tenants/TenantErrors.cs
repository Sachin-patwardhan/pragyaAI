using PragyaAI.SharedKernel.Common;

namespace PragyaAI.Domain.Tenants;

public static class TenantErrors
{
    public static Error NotFound(Guid id) =>
        new(
            "Tenant.NotFound",
            $"Tenant '{id}' was not found.");

    public static Error CodeAlreadyExists(string code) =>
        new(
            "Tenant.CodeAlreadyExists",
            $"Tenant with code '{code}' already exists.");

    public static Error AlreadyActive() =>
        new(
            "Tenant.AlreadyActive",
            "Tenant is already active.");

    public static Error AlreadyInactive() =>
        new(
            "Tenant.AlreadyInactive",
            "Tenant is already inactive.");

    public static Error Deleted() =>
        new(
            "Tenant.Deleted",
            "Tenant has been deleted.");
}