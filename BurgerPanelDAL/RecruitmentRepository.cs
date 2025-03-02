namespace BurgerPanelDAL;

public class RecruitmentRepository
{
    private readonly BurgerPanelDbContext _context;

    public RecruitmentRepository(BurgerPanelDbContext context)
    {
        _context = context;
    }
}