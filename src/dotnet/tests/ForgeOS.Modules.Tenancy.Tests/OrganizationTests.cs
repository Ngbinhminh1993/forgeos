using ForgeOS.Modules.Tenancy.Domain;

namespace ForgeOS.Modules.Tenancy.Tests;

public class OrganizationTests
{
    private static readonly Guid TenantId = Guid.CreateVersion7();

    [Fact]
    public void Create_with_valid_data_gives_organization_in_that_tenant()
    {
        var org = Organization.Create(TenantId, "  Kranji Plant  ");

        Assert.NotEqual(Guid.Empty, org.Id);
        Assert.Equal(TenantId, org.TenantId);
        Assert.Equal("Kranji Plant", org.Name);
    }

    [Fact]
    public void Create_without_tenant_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => Organization.Create(Guid.Empty, "Kranji Plant"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_with_empty_name_is_rejected(string name)
    {
        Assert.Throws<ArgumentException>(() => Organization.Create(TenantId, name));
    }

    [Fact]
    public void Create_with_name_over_100_chars_is_rejected()
    {
        var name = new string('a', 101);

        Assert.Throws<ArgumentException>(() => Organization.Create(TenantId, name));
    }
}