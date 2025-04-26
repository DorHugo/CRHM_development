using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IOptionRepository :  IRepository<Option>
{
    string? ReadOptionTextById(Guid optionId);
}