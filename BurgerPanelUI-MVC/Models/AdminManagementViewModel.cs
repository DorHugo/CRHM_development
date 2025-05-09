using BurgerPanelDomain.User;

namespace BurgerPanelUI_MVC.Models;

public class AdminManagementViewModel
{
    public IList<UserClass> AdminUsers { get; set; }
    public CreateAdminViewModel NewAdminModel { get; set; }
}