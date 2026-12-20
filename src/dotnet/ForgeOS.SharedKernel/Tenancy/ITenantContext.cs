namespace ForgeOS.SharedKernel.Tenancy;

// "Which company (tenant) is THIS request for?" Read-only for everyone.
public interface ITenantContext
{
    Guid? TenantId { get; }   // null = no tenant on the card
}