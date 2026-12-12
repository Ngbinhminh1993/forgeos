namespace ForgeOS.Modules.Tenancy.Domain;

public sealed class Tenant
{
    public const int NameMaxLength = 100;

    public Guid Id { get; }
    public string Name { get; }
    public TenantStatus Status { get; private set; }

    private Tenant(Guid id, string name)
    {
        Id = id;
        Name = name;
        Status = TenantStatus.Active;
    }

    public static Tenant Create(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var trimmed = name.Trim();
        if (trimmed.Length > NameMaxLength)
        {
            throw new ArgumentException(
                $"Tenant name must be {NameMaxLength} characters or fewer.", nameof(name));
        }

        return new Tenant(Guid.CreateVersion7(), trimmed);
    }
}