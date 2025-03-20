using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IQuestionGroupManager : IManager<QuestionGroup>
{
    IEnumerable<QuestionGroup> GetQuestionGroupsByRecruitmentId(Guid recruitmentId);
    QuestionGroup GetQuestionGroupsByCode(string code);
    QuestionGroup GetExtraQuestionFromRecruitmentId(Guid result);
    public void AddAnswersTooExtraQuestion(UserClass user, Dictionary<string, string> answers);
}