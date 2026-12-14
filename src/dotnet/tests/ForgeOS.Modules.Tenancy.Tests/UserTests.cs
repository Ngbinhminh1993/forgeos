using ForgeOS.Modules.Tenancy.Domain;

namespace ForgeOS.Modules.Tenancy.Tests;

public class UserTests
{
    private static readonly Guid TenantId = Guid.CreateVersion7();

    [Fact]
    public void Create_with_valid_data_gives_user_in_that_tenant()
    {
        var user = User.Create(TenantId, "  Eric.Vu@Kranji.com.sg ", "Eric Vu", UserRole.TenantAdmin);

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal(TenantId, user.TenantId);
        Assert.Equal("eric.vu@kranji.com.sg", user.Email);
        Assert.Equal("Eric Vu", user.DisplayName);
        Assert.Equal(UserRole.TenantAdmin, user.Role);
    }

    [Fact]
    public void Create_without_tenant_is_rejected()
    {
        Assert.Throws<ArgumentException>(() =>
            User.Create(Guid.Empty, "eric@kranji.com.sg", "Eric Vu", UserRole.Planner));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("eric@")]
    [InlineData("@kranji.com.sg")]
    [InlineData("eric@kranji")]
    public void Create_with_bad_email_is_rejected(string email)
    {
        Assert.Throws<ArgumentException>(() =>
            User.Create(TenantId, email, "Eric Vu", UserRole.Planner));
    }

    [Fact]
    public void Create_with_empty_display_name_is_rejected()
    {
        Assert.Throws<ArgumentException>(() =>
            User.Create(TenantId, "eric@kranji.com.sg", "  ", UserRole.Planner));
    }

    [Fact]
    public void Create_with_unknown_role_is_rejected()
    {
        Assert.Throws<ArgumentException>(() =>
            User.Create(TenantId, "eric@kranji.com.sg", "Eric Vu", (UserRole)99));
    }
}