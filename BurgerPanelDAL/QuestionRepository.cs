using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL;

public class QuestionRepository : BaseRepository<Question>
{
    public QuestionRepository(BurgerPanelDbContext context) : base(context)
    {
    }
}