namespace ForgeOS.Modules.Tenancy.Domain;

public sealed class User
{
    public const int EmailMaxLength = 254;

    public Guid Id { get; }
    public Guid TenantId { get; }
    public string Email { get; }
    public string DisplayName { get; }
    public UserRole Role { get; private set; }

    private User(Guid id, Guid tenantId, string email, string displayName, UserRole role)
    {
        Id = id;
        TenantId = tenantId;
        Email = email;
        DisplayName = displayName;
        Role = role;
    }

    public static User Create(Guid tenantId, string email, string displayName, UserRole role)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("User must belong to a tenant.", nameof(tenantId));
        }

        if (!Enum.IsDefined(role))
        {
            throw new ArgumentException($"Unknown role: {role}.", nameof(role));
        }

        var normalizedEmail = NormalizeEmail(email);
        var normalizedName = Names.Normalize(displayName, nameof(displayName));

        return new User(Guid.CreateVersion7(), tenantId, normalizedEmail, normalizedName, role);
    }

    private static string NormalizeEmail(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        var normalized = email.Trim().ToLowerInvariant();
        var at = normalized.IndexOf('@');

        var looksValid = at > 0                                 // something before @
            && at == normalized.LastIndexOf('@')                // only one @
            && normalized.IndexOf('.', at) > at + 1             // a dot in the domain, not right after @
            && !normalized.EndsWith('.')                        // domain does not end with a dot
            && normalized.Length <= EmailMaxLength;

        if (!looksValid)
        {
            throw new ArgumentException("Email is not valid.", nameof(email));
        }

        return normalized;
    }
}