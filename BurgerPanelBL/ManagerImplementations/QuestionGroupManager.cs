using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerImplementations;

public class QuestionGroupManager : BaseManager<QuestionGroup, IQuestionGroupRepository>, IQuestionGroupManager
{
    private readonly IQuestionManager _questionManager;
    private readonly IOptionManager _optionManager;
    public QuestionGroupManager(IQuestionGroupRepository repository, IQuestionManager questionManager, IOptionManager optionManager) : base(repository)
    {
        _questionManager = questionManager;
        _optionManager = optionManager;
    }

    public IEnumerable<QuestionGroup> GetQuestionGroupsByRecruitmentId(Guid recruitmentId)
    {
        return Repository.ReadQuestionGroupsByRecruitmentId(recruitmentId);
    }

    public QuestionGroup GetQuestionGroupsByCode(string code)
    {
        return Repository.ReadQuestionGroupsByCode(code);
    }

    public QuestionGroup GetExtraQuestionFromRecruitmentId(Guid result)
    {
        return Repository.ReadExtraQuestionFromRecruitmentId(result);
    }

    public async void AddAnswersTooExtraQuestion(UserClass user, Dictionary<string, string> answers)
    {
        try
        {
            foreach (var questionAndAnswer in answers)
            {
                var questionIdString = questionAndAnswer.Key;
                var answerIdString = questionAndAnswer.Value;
                var question = await _questionManager.GetByIdAsync(Guid.TryParse(questionIdString, out Guid questionId) ? questionId : Guid.Empty);
                question.Choices.Add(Guid.TryParse(user.Id, out Guid userId) ? userId : Guid.Empty, await _optionManager.GetByIdAsync(Guid.TryParse(answerIdString, out Guid answerId) ? answerId : Guid.Empty));
                await _questionManager.ChangeAsync(question);
            }
        }
        catch (Exception e)
        {
            //TODO implement logger
            // ignored
        }
    }

    public IEnumerable<Code> GetAllQuestionGroupsWithCodes(string codes)
    {
        return Repository.ReadAllQuestionGroupsWithCodes(codes);
    }

    public IEnumerable<QuestionGroup> GetAllQuestionGroupsWithQuestionAndOptions(string recruitmentGuid)
    {
        return Repository.ReadAllQuestionGroupsWithQuestionAndOptions(recruitmentGuid);
    }
}