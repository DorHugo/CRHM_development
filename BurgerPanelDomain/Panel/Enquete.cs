using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDomain.Panel;

public class Enquete
{
    public Guid EnqueteId { get; set; } 
    public bool Published { get; set; }
    public List<Question> Questions { get; set; }

    public Enquete()
    {
        EnqueteId = Guid.NewGuid();
        Questions = new List<Question>();
    }
}