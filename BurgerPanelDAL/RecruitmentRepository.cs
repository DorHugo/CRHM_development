using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL;

public class RecruitmentRepository : BaseRepository<Recruitment>
{
    public RecruitmentRepository(BurgerPanelDbContext context) : base(context)
    {
    }
}