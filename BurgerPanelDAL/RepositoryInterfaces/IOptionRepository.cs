using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IOptionRepository :  IRepository<Option>
{
    Task<string?> ReadOptionTextByIdAsync(Guid optionId);
    Task<OrganizationOption> ReadOrganizationOptionByGuidAsync(Guid id);
    string? ReadOptionTextById(Guid optionId);
}