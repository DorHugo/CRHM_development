using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface ICodeRepository : IRepository<Code>
{
    int ReadTotalAmountRecruited(string to);
    int ReadTotalAmountLogedIn(string questiongroupid);
    int ReadTotalAmountParticapating(string questiongroupid);
    Task<Code?> ReadCodeByStringCode(string code);
    IEnumerable<Code> ReadCodesFromQuestionGroup(Guid questionGroupId);
}