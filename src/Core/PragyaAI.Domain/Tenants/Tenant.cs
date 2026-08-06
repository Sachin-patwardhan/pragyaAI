using PragyaAI.SharedKernel.Abstractions;

namespace PragyaAI.Domain.Tenants;

/// <summary>
/// Represents an enterprise tenant within the PragyaAI platform.
/// </summary>
public sealed class Tenant : AggregateRoot<Guid>
{


    /// <summary>
    /// Initializes a new instance of the <see cref="Tenant"/> class.
    /// </summary>
    public Tenant(
        Guid id,
        string code,
        string name,
        LicenseType licenseType,
        string? legalName = null,
        string? contactPerson = null,
        string? email = null,
        string? phone = null)
        : base(id)
    {
        if (licenseType == LicenseType.Unknown)
        {
            throw new ArgumentOutOfRangeException(nameof(licenseType));
        }

        Code = ValidateCode(code);
        Name = ValidateName(name);
        LicenseType = licenseType;

        LegalName = Normalize(legalName);
        ContactPerson = Normalize(contactPerson);
        Email = Normalize(email);
        Phone = Normalize(phone);

        Status = TenantStatus.Pending;
    }

    /// <summary>
    /// Gets the unique tenant code.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the display name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the registered legal name.
    /// </summary>
    public string? LegalName { get; private set; }

    /// <summary>
    /// Gets the primary contact person.
    /// </summary>
    public string? ContactPerson { get; private set; }

    /// <summary>
    /// Gets the contact email.
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// Gets the contact phone number.
    /// </summary>
    public string? Phone { get; private set; }

    /// <summary>
    /// Gets the assigned license.
    /// </summary>
    public LicenseType LicenseType { get; private set; }

    /// <summary>
    /// Gets the current tenant status.
    /// </summary>
    public TenantStatus Status { get; private set; }

    /// <summary>
    /// Renames the tenant.
    /// </summary>
    public void Rename(string name)
    {
        name = ValidateName(name);

        if (Name == name)
        {
            return;
        }

        Name = name;

        Touch();
    }

    /// <summary>
    /// Updates tenant contact information.
    /// </summary>
    public void UpdateContact(
        string? legalName,
        string? contactPerson,
        string? email,
        string? phone)
    {
        if (LegalName == legalName &&
        ContactPerson == contactPerson &&
        Email == email &&
        Phone == phone)
        {
            return;
        }

        LegalName = Normalize(legalName);
        ContactPerson = Normalize(contactPerson);
        Email = Normalize(email);
        Phone = Normalize(phone);

        Touch();
    }

    /// <summary>
    /// Changes the tenant license.
    /// </summary>
    public void ChangeLicense(LicenseType licenseType)
    {
        if (licenseType == LicenseType.Unknown)
        {
            throw new ArgumentOutOfRangeException(nameof(licenseType));
        }

        LicenseType = licenseType;
        Touch();
    }

    /// <summary>
    /// Activates the tenant.
    /// </summary>
    public void Activate()
    {
        if (Status == TenantStatus.Active)
        {
            return;
        }

        Status = TenantStatus.Active;

        Touch();
    }

    /// <summary>
    /// Suspends the tenant.
    /// </summary>
    public void Suspend()
    {
        Status = TenantStatus.Suspended;
        Touch();
    }

    /// <summary>
    /// Deactivates the tenant.
    /// </summary>
    public void Deactivate()
    {
        if (Status == TenantStatus.Inactive)
        {
            return;
        }

        Status = TenantStatus.Inactive;

        Touch();
    }

    /// <summary>
    /// Updates the audit timestamp.
    /// </summary>
    private void Touch()
    {
        SetModified();
    }

    private static string ValidateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException(
                "Tenant code is required.",
                nameof(code));
        }

        code = code.Trim().ToUpperInvariant();

        if (code.Length > TenantConstants.CodeMaxLength)
        {
            throw new ArgumentException(
                $"Tenant code cannot exceed {TenantConstants.CodeMaxLength} characters.",
                nameof(code));
        }

        return code;
    }


    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Tenant name is required.",
                nameof(name));
        }

        name = name.Trim();

        if (name.Length > TenantConstants.NameMaxLength)
        {
            throw new ArgumentException(
                $"Tenant name cannot exceed {TenantConstants.NameMaxLength} characters.",
                nameof(name));
        }

        return name;
    }


    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}