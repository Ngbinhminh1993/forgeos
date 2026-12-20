namespace ForgeOS.Host.Auth;

// Names of our door rules (policies). Use these constants, never typed strings,
// so a typo is a build error, not a silent "access denied".
public static class Policies
{
    // Only users with the Keycloak role "tenant-admin"
    public const string TenantAdmin = "TenantAdmin";

    // Card must carry a valid tenant_id
    public const string TenantMember = "TenantMember";
}
