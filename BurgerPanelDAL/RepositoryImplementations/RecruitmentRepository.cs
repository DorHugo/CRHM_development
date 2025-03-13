using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL;

public class RecruitmentRepository : BaseRepository<Recruitment>, IRecruitmentRepository
{
    public RecruitmentRepository(BurgerPanelDbContext context) : base(context)
    {
    }
}