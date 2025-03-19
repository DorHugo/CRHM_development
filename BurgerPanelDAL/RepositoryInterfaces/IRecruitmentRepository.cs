using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IRecruitmentRepository : IRepository<Recruitment>
{
    public Recruitment? ReadRecruitmentWithPanel(Guid userId);
    public QuestionGroup ReadDefaultQuestionGroups();
    Recruitment ReadRecruitment();// TODO 
}