using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class QuestionManager : BaseManager<Question, IQuestionRepository>, IQuestionManager
{
    protected QuestionManager(IQuestionRepository repository) : base(repository)
    {
    }
}