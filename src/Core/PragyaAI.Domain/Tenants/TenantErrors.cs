using PragyaAI.SharedKernel.Common;

namespace PragyaAI.Domain.Tenants;

public static class TenantErrors
{
    public static Error CodeAlreadyExists(string code) =>
        new(
            "Tenant.CodeAlreadyExists",
            $"Tenant with code '{code}' already exists.");
}