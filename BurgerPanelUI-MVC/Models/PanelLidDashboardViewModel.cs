using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;

namespace BurgerPanelUI_MVC.Models;

public class PanelLidDashboardViewModel
{
    public Guid PanelId { get; set; }
    public required string Topic { get; set; }
    public required string Objective { get; set; }
    public List<Announcement>? Announcements { get; set; }
    public List<Recommendation>? Recommendations { get; set; }
    public List<Facilitation>? Facilitations { get; set; } 
    public List<Document>? Documents { get; set; }
}