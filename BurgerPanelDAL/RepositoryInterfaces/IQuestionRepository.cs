using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IQuestionRepository : IRepository<Question>
{
     void AddToQuestionGroup(Question question, QuestionGroup questionGroup);
     void AddOptionToQuestion(Option option, Question question);
     Question ReadQuestionWithId(string? questionQuestionId);
}