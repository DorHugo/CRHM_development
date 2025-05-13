using System.Collections;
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
    private readonly IOptionRepository? _optionRepository;
    private readonly IQuestionGroupRepository? _questionGroupRepository;
    
    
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
    
    
    public string? GetOptionTextById(Guid optionId)
    {
        return _optionRepository?.ReadOptionTextById(optionId);
    }
    
    public QuestionGroup GetExtraQuestionFromRecruitmentId(Guid result)
    {
        return _questionGroupRepository?.ReadExtraQuestionFromRecruitmentId(result)!;
    }
    
    public IEnumerable<QuestionGroup> GetAllQuestionGroupsWithQuestionAndOptions(string recruitmentGuid)
    {
        return _questionGroupRepository?.ReadAllQuestionGroupsWithQuestionAndOptions(recruitmentGuid)!;
    }
    
    public IEnumerable<Code> GetAllQuestionGroupsWithCodes(string codes)
    {
        return _questionGroupRepository?.ReadAllQuestionGroupsWithCodes(codes)!;
    }

    public IEnumerable<QuestionGroup> GetQuestionGroupsByRecruitmentId(Guid recruitmentGuid)
    {
        return _questionGroupRepository.ReadQuestionGroupsByRecruitmentId(recruitmentGuid) ;
    }

    public IEnumerable<UsedQuestion> GetUsedQuestionsOfQuestionGroup(Guid questionGroup)
    {
        return Repository.ReadUsedQuestionsOfQuestionGroup(questionGroup);
    }

    public QuestionGroup? GetDefaultQuestions()
    {
        return Repository.ReadDefaultQuestions();
    }

    public Recruitment GetRecruitmentWithExtraQuestionGroup(Guid dtoRecruitmentId)
    {
        return Repository.ReadRecruitmentWithExtraQuestionGroup(dtoRecruitmentId);
    }

    public IEnumerable<Option> GetOptionsByQuestionId(Guid questionQuestionId)
    {
        return Repository.ReadOptionsByQuestionId(questionQuestionId);
    }

    public Task AddNewUsedQuestion(UsedQuestion newUsedQuestion)
    {
        return Repository.CreateNewUsedQuestion(newUsedQuestion);
    }

    public IEnumerable<Code> GetNextTenCodesFromQuestionGroupId(Guid questionGroupId, int currentPosition)
    {
        return Repository.ReadNextTenCodesFromQuestionGroupId(questionGroupId, currentPosition);
    }

    public int GetAmountOptionChosenInEnqueteFromOptionId(Guid OptionId)
    {
        return Repository.ReadAmountOptionChosenInEnqueteFromOptionId(OptionId);
    }

    public string? GetGeslachtFromQuestinGroup(QuestionGroup questionGroup)
    {
        return Repository.ReadGeslachtFromQuestinGroup(questionGroup);
    }

    public int GetAmountOptionChosenInEnqueteFromOptionId(Guid OptionId)
    {
        return Repository.ReadAmountOptionChosenInEnqueteFromOptionId(OptionId);
    }
}