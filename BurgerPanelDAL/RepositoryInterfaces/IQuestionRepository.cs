using System.Collections;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IQuestionRepository :  IRepository<Question>
{
    IEnumerable<UsedQuestion> ReadUsedQuestionsOfQuestionGroup(Guid questionGroup);
    QuestionGroup? ReadDefaultQuestions();
    Recruitment ReadRecruitmentWithExtraQuestionGroup(Guid dtoRecruitmentId);
    IEnumerable<Option> ReadOptionsByQuestionId(Guid questionQuestionId);
    Task CreateNewUsedQuestion(UsedQuestion newUsedQuestion);
    IEnumerable<Code> ReadCodesFromQuestionGroupId(Guid questionGroupId);
}