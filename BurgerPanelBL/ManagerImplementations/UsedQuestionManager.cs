using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class UsedQuestionManager : BaseManager<UsedQuestion, IUsedQuestionRepository>, IUsedQuestionManager
{
    public UsedQuestionManager(IUsedQuestionRepository repository) : base(repository)
    {
    }

    public void AddQuestionGroupToUsedQuestion(UsedQuestion question, QuestionGroup questionGroup)
    {
        Repository.AddQuestionGroupToUsedQuestion(question, questionGroup);
    }
    
    public void AddChosenOptionToUsedQuestion(Option option, UsedQuestion question)
    {
        Repository.AddChosenOptionToUsedQuestion(option, question);
    }
}