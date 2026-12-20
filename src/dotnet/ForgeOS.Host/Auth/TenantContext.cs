using ForgeOS.SharedKernel.Tenancy;

namespace ForgeOS.Host.Auth;

// The sticky note: one per request (scoped). Only the Host writes it.
internal sealed class TenantContext : ITenantContext
{
    public Guid? TenantId { get; private set; }

    // Bad or missing text -> null, never a crash.
    public void Set(string? value) =>
        TenantId = Guid.TryParse(value, out var id) ? id : null;
}