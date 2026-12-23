using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ForgeOS.Modules.Tenancy.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantRowLevelSecurity : Migration
    {
        // The tenant of this database session, or NULL when nothing is set.
        // NULL never equals anything, so "no tenant" sees 0 rows (fail closed).
        private const string CurrentTenant =
            "NULLIF(current_setting('app.tenant_id', true), '')::uuid";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) The app's own database role: a normal worker, NOT owner or superuser,
            //    so the locks apply to it. No password here (nothing secret in Git).
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'forgeos_app') THEN
                        CREATE ROLE forgeos_app NOLOGIN;
                    END IF;
                END $$;
                GRANT USAGE ON SCHEMA tenancy TO forgeos_app;
                GRANT SELECT, INSERT, UPDATE, DELETE
                    ON tenancy.tenants, tenancy.organizations, tenancy.users TO forgeos_app;
                """);

            // 2) Lock the three drawers.
            migrationBuilder.Sql("""
                ALTER TABLE tenancy.tenants       ENABLE ROW LEVEL SECURITY;
                ALTER TABLE tenancy.organizations ENABLE ROW LEVEL SECURITY;
                ALTER TABLE tenancy.users         ENABLE ROW LEVEL SECURITY;
                """);

            // 3) The lock rule: USING = what you may SEE, WITH CHECK = what you may WRITE.
            migrationBuilder.Sql($"""
                CREATE POLICY tenant_isolation ON tenancy.tenants
                    USING ("Id" = {CurrentTenant}) WITH CHECK ("Id" = {CurrentTenant});
                CREATE POLICY tenant_isolation ON tenancy.organizations
                    USING ("TenantId" = {CurrentTenant}) WITH CHECK ("TenantId" = {CurrentTenant});
                CREATE POLICY tenant_isolation ON tenancy.users
                    USING ("TenantId" = {CurrentTenant}) WITH CHECK ("TenantId" = {CurrentTenant});
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Undo in reverse order: rules, locks, then the role.
            migrationBuilder.Sql("""
                DROP POLICY IF EXISTS tenant_isolation ON tenancy.users;
                DROP POLICY IF EXISTS tenant_isolation ON tenancy.organizations;
                DROP POLICY IF EXISTS tenant_isolation ON tenancy.tenants;
                ALTER TABLE tenancy.users         DISABLE ROW LEVEL SECURITY;
                ALTER TABLE tenancy.organizations DISABLE ROW LEVEL SECURITY;
                ALTER TABLE tenancy.tenants       DISABLE ROW LEVEL SECURITY;
                REVOKE ALL ON tenancy.tenants, tenancy.organizations, tenancy.users FROM forgeos_app;
                REVOKE USAGE ON SCHEMA tenancy FROM forgeos_app;
                DROP ROLE IF EXISTS forgeos_app;
                """);
        }
    }
}