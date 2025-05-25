using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IQuestionManager : IManager<Question>
{
    Task AddQuestionGroupToUsedQuestionAsync(UsedQuestion question, QuestionGroup questionGroup);
    Task<IEnumerable<QuestionGroup>> GetAllQuestionGroupsWithQuestionAndOptions();
    Task<string?> GetOptionTextById(Guid optionId);
    Task<QuestionGroup?> GetExtraQuestionFromRecruitmentId(Guid recruitmentId);
    string? GetGenderFromQuestionGroup(QuestionGroup questionGroup);
    Task<IEnumerable<QuestionGroup>> GetQuestionGroupsByRecruitmentId(Guid recruitmentGuid);
    Task<IEnumerable<UsedQuestion>> GetUsedQuestionsOfQuestionGroup(Guid questionGroup);
    Task<QuestionGroup?> GetDefaultQuestions();
    Task<Recruitment?> GetRecruitmentWithExtraQuestionGroup(Guid dtoRecruitmentId);
    Task<IEnumerable<Option>> GetOptionsByQuestionId(Guid questionQuestionId);
    IEnumerable<Code> GetNextTenCodesFromQuestionGroupId(Guid questionGroupId, int currentPosition);
    Task<int> GetAmountOptionChosenInEnqueteFromOptionId(Guid optionId);
    Task<bool> AddNewUsedQuestionAsync(QuestionGroup? questionGroup, Question question, Option option, UserClass? user);
}