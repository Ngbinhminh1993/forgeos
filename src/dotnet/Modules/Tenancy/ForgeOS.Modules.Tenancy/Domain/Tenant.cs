namespace ForgeOS.Modules.Tenancy.Domain;

public sealed class Tenant
{
    public const int NameMaxLength = Names.MaxLength;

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
        var normalized = Names.Normalize(name, nameof(name));

        return new Tenant(Guid.CreateVersion7(), normalized);
    }

    public void Suspend()
    {
        if (Status == TenantStatus.Suspended)
        {
            throw new InvalidOperationException("Tenant is already suspended.");
        }

        Status = TenantStatus.Suspended;
    }

    public void Activate()
    {
        if (Status == TenantStatus.Active)
        {
            throw new InvalidOperationException("Tenant is already active.");
        }

        Status = TenantStatus.Active;
    }
}