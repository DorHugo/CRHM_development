using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IOptionRepository :  IRepository<Option>
{
    void AddChosenOptionToUsedOption(Option option, UsedOption question);
    string? ReadOptionTextById(Guid optionId);
}