using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class QuestionManager : BaseManager<Question, IQuestionRepository>,IQuestionManager
{
    private readonly IUsedQuestionRepository? _usedQuestionRepository;
    private readonly IOptionRepository? _optionRepository;
    
    
    public QuestionManager(IQuestionRepository repository, IUsedQuestionRepository usedQuestionRepository) : base(repository)
    {
        _usedQuestionRepository = usedQuestionRepository;
    }
    
    public QuestionManager(IQuestionRepository repository) : base(repository)
    {
        
    }
    
    public void AddQuestionGroupToUsedQuestion(UsedQuestion question, QuestionGroup questionGroup)
    {
        _usedQuestionRepository.AddQuestionGroupToUsedQuestion(question, questionGroup);
    } 

    public void AddChosenOptionToUsedQuestion(Option option, UsedOption question)
    {
        //TODO rework in correct repo
        _usedQuestionRepository.AddChosenOptionToUsedQuestion(option, question);
    }
}