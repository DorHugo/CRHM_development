using System.Linq.Expressions;
using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IQuestionManager : IManager<Question>
{
    void AddQuestionGroupToUsedQuestion(UsedQuestion question, QuestionGroup questionGroup);
    void AddChosenOptionToUsedOption(Option option, UsedOption question);
    Task<QuestionGroup>? AddAsync(QuestionGroup entity);
    string? GetOptionTextById(Guid optionId);
}