namespace ForgeOS.Modules.Tenancy.Domain;

public sealed class Organization
{
    public const int NameMaxLength =  Names.MaxLength;

    public Guid Id { get; }
    public Guid TenantId { get; }
    public string Name { get; }

    private Organization(Guid id, Guid tenantId, string name)
    {
        Id = id;
        TenantId = tenantId;
        Name = name;
    }

    public static Organization Create(Guid tenantId, string name)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("Organization must belong to a tenant.", nameof(tenantId));
        }

        var normalized = Names.Normalize(name, nameof(name));

        return new Organization(Guid.CreateVersion7(), tenantId, normalized);
    }
}