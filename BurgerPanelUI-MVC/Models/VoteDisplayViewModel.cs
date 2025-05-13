using System.Text.Json.Serialization;
using BurgerPanelDomain.Panel;

namespace BurgerPanelUI_MVC.Models;

public class VoteDisplayViewModel
{
    public string UserName { get; set; }
    
    public string Voted { get; set; }
    public string? Comment { get; set; }
}
