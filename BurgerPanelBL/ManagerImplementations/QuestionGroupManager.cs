using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class QuestionGroupManager : BaseManager<QuestionGroup, IQuestionGroupRepository>,
    IQuestionGroupManager
{
    public QuestionGroupManager(IQuestionGroupRepository repository) : base(repository)
    {
    }
}