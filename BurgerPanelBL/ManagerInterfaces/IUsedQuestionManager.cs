using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IUsedQuestionManager : IManager<UsedQuestion>
{
    void AddQuestionGroupToUsedQuestion(UsedQuestion question, QuestionGroup questionGroup);
    void AddChosenOptionToUsedQuestion(Option option, UsedQuestion question);
}