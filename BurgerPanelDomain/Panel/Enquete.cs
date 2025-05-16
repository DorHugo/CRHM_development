using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDomain.Panel;

public class Enquete
{
    public Guid EnqueteId { get; set; } 
    public bool Published { get; set; }
    public List<Question> Questions { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public Enquete()
    {
        EnqueteId = Guid.NewGuid();
        StartDate = DateOnly.FromDateTime(DateTime.UtcNow);
        Questions = new List<Question>();
    }
}