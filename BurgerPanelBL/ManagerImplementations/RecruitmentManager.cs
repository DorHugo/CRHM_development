using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class RecruitmentManager : BaseManager<Recruitment, IRecruitmentRepository>, IRecruitmentManager
{
    protected RecruitmentManager(IRecruitmentRepository repository) : base(repository)
    {
    }

    public List<Code> GenerateCodes(int amount, QuestionGroup questionGroup)
    {
        for (var i = 0; i < amount; i++)
        {
        }

        throw new NotImplementedException();
    }

    public Recruitment? GetRecruitmentWithPanel(string userId)  
    {
        return Repository.ReadRecruitmentWithPanel(userId);
    }

    public List<QuestionGroup> GetDefaultQuestionGroups()
    {
        return Repository.ReadDefaultQuestionGroups();
    }
}