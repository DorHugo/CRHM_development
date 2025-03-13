using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL;

public class QuestionManager : BaseManager<Question>, IQuestionManager
{
    protected QuestionManager(BaseRepository<Question> repository) : base(repository)
    {
    }
}