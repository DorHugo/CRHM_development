using System.Linq.Expressions;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class UsedQuestionManager : BaseManager<UsedQuestion, IUsedQuestionRepository>, IUsedQuestionManager,
    IManager<Option>
{
    public UsedQuestionManager(IUsedQuestionRepository repository) : base(repository)
    {
    }

    public Task<Option> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<Option> AddAsync(Option entity)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ChangeAsync(Option entity)
    {
        throw new NotImplementedException();
    }

    public Task<bool> RemoveAsync(Option entity)
    {
        throw new NotImplementedException();
    }

    public IAsyncEnumerable<Option> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Option>> GetAsync(Expression<Func<Option, bool>> predicate)
    {
        throw new NotImplementedException();
    }

    public Task AddBatchAsync(IEnumerable<Option> entities)
    {
        throw new NotImplementedException();
    }

    public void AddQuestionGroupToUsedQuestion(UsedQuestion question, QuestionGroup questionGroup)
    {
        Repository.AddQuestionGroupToUsedQuestion(question, questionGroup);
    }

    public void AddChosenOptionToUsedQuestion(Option option, UsedOption question)
    {
        Repository.AddChosenOptionToUsedQuestion(option, question);
    }
}