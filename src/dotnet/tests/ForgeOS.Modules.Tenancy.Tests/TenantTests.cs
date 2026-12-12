using ForgeOS.Modules.Tenancy.Domain;

namespace ForgeOS.Modules.Tenancy.Tests;

public class TenantTests
{
    [Fact]
    public void Create_with_valid_name_gives_active_tenant()
    {
        var tenant = Tenant.Create("  Kranji Machine Care  ");

        Assert.NotEqual(Guid.Empty, tenant.Id);
        Assert.Equal("Kranji Machine Care", tenant.Name);
        Assert.Equal(TenantStatus.Active, tenant.Status);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_with_empty_name_is_rejected(string name)
    {
        Assert.Throws<ArgumentException>(() => Tenant.Create(name));
    }

    [Fact]
    public void Create_with_name_over_100_chars_is_rejected()
    {
        var name = new string('a', 101);

        Assert.Throws<ArgumentException>(() => Tenant.Create(name));
    }

        [Fact]
    public void Suspend_active_tenant_makes_it_suspended()
    {
        var tenant = Tenant.Create("Kranji Machine Care");

        tenant.Suspend();

        Assert.Equal(TenantStatus.Suspended, tenant.Status);
    }

    [Fact]
    public void Suspend_already_suspended_tenant_is_rejected()
    {
        var tenant = Tenant.Create("Kranji Machine Care");
        tenant.Suspend();

        Assert.Throws<InvalidOperationException>(() => tenant.Suspend());
    }

    [Fact]
    public void Activate_suspended_tenant_makes_it_active()
    {
        var tenant = Tenant.Create("Kranji Machine Care");
        tenant.Suspend();

        tenant.Activate();

        Assert.Equal(TenantStatus.Active, tenant.Status);
    }

    [Fact]
    public void Activate_active_tenant_is_rejected()
    {
        var tenant = Tenant.Create("Kranji Machine Care");

        Assert.Throws<InvalidOperationException>(() => tenant.Activate());
    }
}