using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryImplementations;

public class OptionRepository : BaseRepository<Option>, IOptionRepository
{
    public OptionRepository(BurgerPanelDbContext context) : base(context)
    {
    }

    public void AddChosenOptionToUsedOption(Option option, UsedOption question)
    {
        question.Option = option;
        _context.UsedOptions.Add(question);
        _context.SaveChanges();
    }

    public string? ReadOptionTextById(Guid optionId)
    {
       return _context.Options
            .Where(o => o.OptionId == optionId)
            .Select(o => o.OptionText)
            .FirstOrDefault();
    }
}