using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDomain.Panel;

public class Enquete
{
    public Enquete()
    {
        EnqueteId = Guid.NewGuid();
        StartDate = DateOnly.FromDateTime(DateTime.UtcNow);
        Questions = new List<Question>();
    }

    public Enquete(bool published, List<Question> questions, DateOnly startDate, DateOnly? endDate)
    {
        EnqueteId = Guid.NewGuid();
        Published = published;
        Questions = questions;
        StartDate = startDate;
        EndDate = endDate;
    }

    public Guid EnqueteId { get; set; }
    public bool Published { get; set; }
    public List<Question> Questions { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}