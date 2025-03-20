using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class QuestionGroupManager : BaseManager<QuestionGroup, IQuestionGroupRepository>, IQuestionGroupManager
{
    public QuestionGroupManager(IQuestionGroupRepository repository) : base(repository)
    {
    }

    public IEnumerable<QuestionGroup> GetQuestionGroupsByRecruitmentId(Guid recruitmentId)
    {
        return Repository.ReadQuestionGroupsByRecruitmentId(recruitmentId);
    }

    public QuestionGroup GetQuestionGroupsByCode(string code)
    {
        return Repository.ReadQuestionGroupsByCode(code);
    }

    public QuestionGroup GetExtraQuestionFromRecruitmentId(Guid result)
    {
        return Repository.ReadExtraQuestionFromRecruitmentId(result);
    }
}