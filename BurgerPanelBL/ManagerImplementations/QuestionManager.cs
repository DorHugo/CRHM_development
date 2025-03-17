using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class QuestionManager : BaseManager<Question, IQuestionRepository>, IQuestionManager
{
    public QuestionManager(IQuestionRepository repository) : base(repository)
    {
    }

    public void AddToQuestionGroup(Question question, QuestionGroup questionGroup)
    {
        Repository.AddToQuestionGroup(question, questionGroup);
    }
    
    public void AddOptionToQuestion(Option option, Question question)
    {
        Repository.AddOptionToQuestion(option, question);
    }

    public Question GetQuestionWithId(string? questionQuestionId)
    {
        return Repository.ReadQuestionWithId(questionQuestionId);
    }
}