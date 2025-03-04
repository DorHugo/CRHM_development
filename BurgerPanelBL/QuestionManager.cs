using BurgerPanelDAL;
using BurgerPanelDAL.RepositoryInterfaces;

namespace BurgerPanelBL;

public class QuestionManager //TODO implement interface
{
    private IQuestionRepository _repository;

    public QuestionManager(BurgerPanelDbContext context)
    {
        _repository = new QuestionRepository(context);
    }
}