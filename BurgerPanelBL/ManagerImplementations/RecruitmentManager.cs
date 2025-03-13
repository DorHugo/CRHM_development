using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL;

public class RecruitmentManager : BaseManager<Recruitment>, IRecruitmentManager
{
    protected RecruitmentManager(BaseRepository<Recruitment> repository) : base(repository)
    {
    }

    public List<Code> GenerateCodes(int amount, QuestionGroup questionGroup)
    {
        for (var i = 0; i < amount; i++)
        {
        }

        throw new NotImplementedException();
    }
}