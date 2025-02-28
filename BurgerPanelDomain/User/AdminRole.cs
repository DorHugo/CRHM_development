namespace BurgerPanelDomain.User;

public class AdminRole : Roles
{
    public AdminRole()
    {
        Id = Guid.NewGuid();
    }

    public AdminRole(Guid id)
    {
        Id = id;
    }
}