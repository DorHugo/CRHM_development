using BurgerPanelDomain.ContentManagement;

namespace BurgerPanelDomain.Panel;

public class TimeLine
{
    public TimeLine()
    {
        TimeLineId = Guid.NewGuid();
    }

    public Guid TimeLineId { get; set; }
    public PanelClass Panel { get; set; }
    public DateTime PosTime { get; set; }
    public string? Title { get; set; }
    public string? Contect { get; set; }
    public PanelPhase? PanelPhase { get; set; }
    public Document? Document { get; set; }
    public Facilitation? Facilitation { get; set; }
}