using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerImplementations;

public class QuestionManager(
    IQuestionRepository repository,
    IUsedQuestionRepository usedQuestionRepository,
    IQuestionGroupRepository questionGroupRepository,
    IOptionRepository optionRepository)
    : BaseManager<Question, IQuestionRepository>(repository), IQuestionManager
{
    /// <summary>
    ///     Adds a questionGroup to a usedQuestion
    /// </summary>
    /// <param name="question"></param>
    /// <param name="questionGroup"></param>
    public async Task AddQuestionGroupToUsedQuestionAsync(UsedQuestion question, QuestionGroup questionGroup)
    {
        question.QuestionGroup = questionGroup;
        await usedQuestionRepository.CreateUsedQuestionAsync(question);
    }

    /// <summary>
    ///     gets the text from an option
    /// </summary>
    /// <param name="optionId"></param>
    /// <returns>The text from an option</returns>
    public Task<string?> GetOptionTextById(Guid optionId)
    {
        return optionRepository.ReadOptionTextByIdAsync(optionId);
    }

    /// <summary>
    ///     gets the extra questions from a recruitment
    /// </summary>
    /// <param name="recruitmentId"></param>
    /// <returns></returns>
    public Task<QuestionGroup?> GetExtraQuestionFromRecruitmentId(Guid recruitmentId)
    {
        return questionGroupRepository.ReadExtraQuestionFromRecruitmentIdAsync(recruitmentId)!;
    }

    public string? GetGenderFromQuestionGroup(QuestionGroup questionGroup)
    {
        return Repository.ReadGeslachtFromQuestionGroup(questionGroup);
    }

    /// <summary>
    ///     gets all questionGroups with questions and options
    /// </summary>
    /// <returns>An IEnumerable of questionGroup</returns>
    public Task<IEnumerable<QuestionGroup>> GetAllQuestionGroupsWithQuestionAndOptions()
    {
        return questionGroupRepository.ReadAllQuestionGroupsWithQuestionAndOptionsAsync();
    }

    /// <summary>
    ///     gets a list of questionGroups from a recruitment
    /// </summary>
    /// <param name="recruitmentGuid"></param>
    /// <returns>An IEnumerable of questionGroup</returns>
    public Task<IEnumerable<QuestionGroup>> GetQuestionGroupsByRecruitmentId(Guid recruitmentGuid)
    {
        return questionGroupRepository.ReadQuestionGroupsByRecruitmentIdAsync(recruitmentGuid);
    }

    /// <summary>
    ///     Gets the usedQuestions of a questionGroup
    /// </summary>
    /// <param name="questionGroup"></param>
    /// <returns>An IEnumerable of usedQuestion</returns>
    public Task<IEnumerable<UsedQuestion>> GetUsedQuestionsOfQuestionGroup(Guid questionGroup)
    {
        return Repository.ReadUsedQuestionsOfQuestionGroupAsync(questionGroup);
    }

    /// <summary>
    ///     Gets the default questions
    /// </summary>
    /// <returns>A questionGroup (nullable)</returns>
    public Task<QuestionGroup?> GetDefaultQuestions()
    {
        return Repository.ReadDefaultQuestionsAsync();
    }

    /// <summary>
    ///     Gets a recruitment with its extra questions
    /// </summary>
    /// <param name="dtoRecruitmentId"></param>
    /// <returns>A recruitment (nullable)</returns>
    public Task<Recruitment?> GetRecruitmentWithExtraQuestionGroup(Guid dtoRecruitmentId)
    {
        return Repository.ReadRecruitmentWithExtraQuestionGroupAsync(dtoRecruitmentId);
    }

    /// <summary>
    ///     Gets the options from a question
    /// </summary>
    /// <param name="questionQuestionId"></param>
    /// <returns>An IEnumerable of option</returns>
    public Task<IEnumerable<Option>> GetOptionsByQuestionId(Guid questionQuestionId)
    {
        return Repository.ReadOptionsByQuestionIdAsync(questionQuestionId);
    }

    /// <summary>
    ///     Adds a new used question
    /// </summary>
    /// <param name="questionGroup"></param>
    /// <param name="question"></param>
    /// <param name="option"></param>
    /// <param name="user"></param>
    /// <returns>Whether the add succeeded or not</returns>
    public async Task<bool> AddNewUsedQuestionAsync(QuestionGroup? questionGroup, Question question, Option option,
        UserClass? user)
    {
        var newUsedQuestion = new UsedQuestion(questionGroup, question, option, user);
        return await Repository.CreateUsedQuestionAsync(newUsedQuestion);
    }

    /// <summary>
    ///     Gets the next 10 codes from a questionGroup
    /// </summary>
    /// <param name="questionGroupId"></param>
    /// <param name="currentPosition"></param>
    /// <returns></returns>
    public IEnumerable<Code> GetNextTenCodesFromQuestionGroupId(Guid questionGroupId, int currentPosition)
    {
        return Repository.ReadNextTenCodesFromQuestionGroupId(questionGroupId, currentPosition);
    }

    /// <summary>
    ///     Gets the amount of chosen options in an enquete
    /// </summary>
    /// <param name="optionId"></param>
    /// <returns>The amount of chosen options in an enquete</returns>
    public Task<int> GetAmountOptionChosenInEnqueteFromOptionId(Guid optionId)
    {
        return Repository.ReadAmountOptionChosenInEnqueteFromOptionIdAsync(optionId);
    }

    /// <summary>
    ///     Gets the gender of a questionGroup
    /// </summary>
    /// <param name="questionGroup"></param>
    /// <returns>The gender of a questionGroup</returns>
    public string? GetGeslachtFromQuestionGroup(QuestionGroup questionGroup)
    {
        return Repository.ReadGeslachtFromQuestionGroup(questionGroup);
    }
}