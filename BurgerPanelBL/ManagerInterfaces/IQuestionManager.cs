using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IQuestionManager : IManager<Question>
{
    void AddToQuestionGroup(Question question, QuestionGroup questionGroup);
    void AddOptionToQuestion(Option option, Question question);
    Question GetQuestionWithId(string? questionQuestionId);
}