using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IQuestionManager : IManager<Question>
{
    void AddQuestionGroupToUsedQuestion(UsedQuestion question, QuestionGroup questionGroup);
    void AddChosenOptionToUsedQuestion(Option option, UsedOption question);
}