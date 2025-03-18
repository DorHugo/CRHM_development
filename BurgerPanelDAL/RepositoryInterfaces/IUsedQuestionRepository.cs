using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IUsedQuestionRepository : IRepository<UsedQuestion>
{
     void AddQuestionGroupToUsedQuestion(UsedQuestion question, QuestionGroup questionGroup);
     void AddChosenOptionToUsedQuestion(Option option, UsedQuestion question);
}