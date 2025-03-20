using System.Linq.Expressions;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class QuestionManager : BaseManager<Question, IQuestionRepository>,IQuestionManager
{
    private readonly IUsedQuestionRepository? _usedQuestionRepository;
    private readonly IRepository<QuestionGroup>? _questionGroupRepository;
    private readonly IOptionRepository? _optionRepository;
    
    
    public QuestionManager(IQuestionRepository repository, IUsedQuestionRepository usedQuestionRepository, IQuestionGroupRepository? questionGroupRepository, IOptionRepository? optionRepository) : base(repository)
    {
        _usedQuestionRepository = usedQuestionRepository;
        _questionGroupRepository = questionGroupRepository;
        _optionRepository = optionRepository;
    }

    public void AddQuestionGroupToUsedQuestion(UsedQuestion question, QuestionGroup questionGroup)
    {
        _usedQuestionRepository?.AddQuestionGroupToUsedQuestion(question, questionGroup);
    } 

    public void AddChosenOptionToUsedOption(Option option, UsedOption question)
    {
        _optionRepository?.AddChosenOptionToUsedOption(option, question);
    }

    public Task<QuestionGroup>? AddAsync(QuestionGroup entity)
    {
       return _questionGroupRepository?.CreateAsync(entity);
    }

    public string? GetOptionTextById(Guid optionId)
    {
        return _optionRepository?.ReadOptionTextById(optionId);
    }
}