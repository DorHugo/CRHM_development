using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface ICodeRepository : IRepository<Code>
{
    Task<Code?> ReadCodeByStringCode(string code);
    IEnumerable<Code> ReadCodesFromQuestionGroup(Guid questionGroupId);
}