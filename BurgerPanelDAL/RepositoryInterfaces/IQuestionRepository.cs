using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IQuestionRepository : IRepository<Question>
{
    Task<IEnumerable<UsedQuestion>> ReadUsedQuestionsOfQuestionGroupAsync(Guid questionGroup);
    Task<QuestionGroup?> ReadDefaultQuestionsAsync();
    Task<Recruitment?> ReadRecruitmentWithExtraQuestionGroupAsync(Guid recruitmentId);
    Task<IEnumerable<Option>> ReadOptionsByQuestionIdAsync(Guid questionQuestionId);
    Task<bool> CreateUsedQuestionAsync(UsedQuestion newUsedQuestion);
    IEnumerable<Code> ReadNextTenCodesFromQuestionGroupId(Guid questionGroupId, int currentPosition);
    Task<int> ReadAmountOptionChosenInEnqueteFromOptionIdAsync(Guid optionId);
    string? ReadGeslachtFromQuestionGroup(QuestionGroup questionGroup);
}