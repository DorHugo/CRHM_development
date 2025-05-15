using System.Collections;
using System.Linq.Expressions;
using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IQuestionManager : IManager<Question>
{
    void AddQuestionGroupToUsedQuestion(UsedQuestion question, QuestionGroup questionGroup);
    IEnumerable<QuestionGroup> GetAllQuestionGroupsWithQuestionAndOptions(string recruitmentGuid);
    string? GetOptionTextById(Guid optionId);
    QuestionGroup GetExtraQuestionFromRecruitmentId(Guid result);

    IEnumerable<Code> GetAllQuestionGroupsWithCodes(string codes);
    IEnumerable<QuestionGroup> GetQuestionGroupsByRecruitmentId(Guid recruitmentGuid);
    IEnumerable<UsedQuestion> GetUsedQuestionsOfQuestionGroup(Guid questionGroup);
    QuestionGroup? GetDefaultQuestions();
    Recruitment GetRecruitmentWithExtraQuestionGroup(Guid dtoRecruitmentId);
    IEnumerable<Option> GetOptionsByQuestionId(Guid questionQuestionId);
    Task AddNewUsedQuestion(UsedQuestion newUsedQuestion);
    IEnumerable<Code> GetNextTenCodesFromQuestionGroupId(Guid questionGroupId,int currentPosition);
    int GetAmountOptionChosenInEnqueteFromOptionId(Guid OptionId);
    string? GetGeslachtFromQuestinGroup(QuestionGroup questionGroup);
}