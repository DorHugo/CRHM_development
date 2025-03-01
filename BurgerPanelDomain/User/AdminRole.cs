namespace BurgerPanelDomain.User;

public sealed class AdminRole : Roles
{
    public AdminRole()
    {
        Id = Guid.NewGuid().ToString();
    }

    public AdminRole(string id)
    {
        Id = id;
    }
}