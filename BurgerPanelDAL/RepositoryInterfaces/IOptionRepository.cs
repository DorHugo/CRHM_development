using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IOptionRepository : IRepository<Option>
{
    Task<string?> ReadOptionTextByIdAsync(Guid optionId);
}