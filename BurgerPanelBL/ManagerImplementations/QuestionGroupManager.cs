using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class QuestionGroupManager(IQuestionGroupRepository repository)
    : BaseManager<QuestionGroup, IQuestionGroupRepository>(repository),
        IQuestionGroupManager;