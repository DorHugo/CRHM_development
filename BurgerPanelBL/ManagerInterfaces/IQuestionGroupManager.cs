using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IQuestionGroupManager : IManager<QuestionGroup>
{
    IEnumerable<QuestionGroup> GetQuestionGroupsByRecruitmentId(Guid recruitmentId);
    QuestionGroup GetQuestionGroupsByCode(string code);
    QuestionGroup GetExtraQuestionFromRecruitmentId(Guid result);
}