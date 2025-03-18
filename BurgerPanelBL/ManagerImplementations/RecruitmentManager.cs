using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class RecruitmentManager : BaseManager<Recruitment, IRecruitmentRepository>, IRecruitmentManager
{
    public RecruitmentManager(IRecruitmentRepository repository) : base(repository)
    {
    }

    public List<Code> GenerateCodes(int amount, QuestionGroup group)
    {
       List<Code> codes = new List<Code>();
       HashSet<string> uniqueCodes = new HashSet<string>();

       for (int i = 0; i < amount; i++)
       {
           string code;
           do
           {
               code =
                   $"{group.Questions.First().QuestionText.Substring(0, 3).ToUpper()}-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";
           } while (!uniqueCodes.Add(code));
           codes.Add(new Code(group, code));
       }
       return codes;
    }
    
    public Recruitment? GetRecruitmentWithPanel(string userId)  
    {
        return Repository.ReadRecruitmentWithPanel(userId);
    }

    public QuestionGroup GetDefaultQuestionGroups()
    {
        return Repository.ReadDefaultQuestionGroups();
    }
}