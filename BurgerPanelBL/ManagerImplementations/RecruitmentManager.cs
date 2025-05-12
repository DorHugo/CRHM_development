using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace BurgerPanelBL.ManagerImplementations;

public class RecruitmentManager : BaseManager<Recruitment, IRecruitmentRepository>, IRecruitmentManager
{
    private readonly ICodeManager _codeManager;
    private readonly IEmailSender _emailSender;
    private readonly IOptionRepository _optionRepository;
    private readonly IQuestionManager _questionManager;

    public RecruitmentManager(IRecruitmentRepository repository, IEmailSender emailSender,
        IQuestionManager questionManager, IOptionRepository optionRepository, ICodeManager codeManager) :
        base(repository)
    {
        _emailSender = emailSender;
        _questionManager = questionManager;
        _optionRepository = optionRepository;
        _codeManager = codeManager;
    }

    public async Task<bool> GenerateCodes(int? amount, QuestionGroup group)
    {
        try
        {
            List<Code> codes = [];
            var uniqueCodes = new HashSet<string>();

            for (var i = 0; i < amount; i++)
            {
                string code;
                do
                {
                    code =
                        $"{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";
                } while (!uniqueCodes.Add(code));

                codes.Add(new Code(group, code));
                await _codeManager.AddAsync(c =>
                {
                    c.Group = group;
                    c.Value = code;
                    c.SignedUp = false;
                    c.Participating = false;
                    c.GroupId = group.QuestionGroupId;
                });
            }

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public Recruitment? GetRecruitmentWithPanelFromUser(Guid userId)
    {
        return Repository.ReadRecruitmentWithPanelByUser(userId);
    }

    public void SendMailsTooSelectedParticipants(Recruitment recruitment, string subject, string body)
    {
        foreach (var participant in recruitment.Panel.Participants)
            if (participant.User.Email != null)
                _emailSender.SendEmailAsync(participant.User.Email,
                    subject, body);
    }

    public Recruitment GetRecruitmentWithPanel(Guid id = default)
    {
        return Repository.ReadRecruitmentWithPanel(id);
    }

    public Recruitment GetExtraQuestionFromRecruitmentId(Guid result)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<QuestionGroup> GetQuestionGroupsByRecruitmentId(Guid recruitmentId)
    {
        return Repository.ReadQuestionGroupsByRecruitmentId(recruitmentId);
    }

    public async void AddAnswersTooExtraQuestion(UserClass user, Dictionary<string, string> answers)
    {
        try
        {
            foreach (var questionAndAnswer in answers)
            {
                var questionIdString = questionAndAnswer.Key;
                var answerIdString = questionAndAnswer.Value;
                var question = await _questionManager.GetByIdAsync(Guid.TryParse(questionIdString, out var questionId)
                    ? questionId
                    : Guid.Empty)!;
                question.Choices.Add(Guid.TryParse(user.Id, out var userId) ? userId : Guid.Empty,
                    await _optionRepository.ReadByIdAsync(Guid.TryParse(answerIdString, out var answerId)
                        ? answerId
                        : Guid.Empty)!);
                await _questionManager.ChangeAsync(question);
            }
        }
        catch (Exception e)
        {
            //TODO implement logger
            // ignored
        }
    }

    public Task<Recruitment?> GetRecruitmentFromCode(string code)
    {
        return Repository.ReadRecruitmentFromCode(code);
    }

    public Task<int> GetCurrentSizeOfRecruitment(Guid recruitmentGuid)
    {
        var questiongroups = Repository.ReadQuestionGroupsByRecruitmentId(recruitmentGuid);
        int totalCurrentSize = 0;
        foreach (var questiongroup in questiongroups)
        {
            totalCurrentSize += questiongroup.Codes.Where(c => c.Participating).Count();
        }

        return Task.FromResult(totalCurrentSize);
    }

    public Recruitment? GetRecruitmentFromPanelIdWithCodes(Guid panelId)
    {
        return Repository.ReadRecruitmentFromPanelIdWithCodes(panelId);
    }

    public Recruitment GetRecruitmentWithPanelAndParticipants(Guid recruitmentId)
    {
        return Repository.ReadRecruitmentWithPanelAndParticipants(recruitmentId);
    }

    public Recruitment GetRecruitmentWithQuestionGroups(Guid recruitmentId)
    {
        return Repository.ReadRecruitmentWithQuestionGroups(recruitmentId);
    }


    public Recruitment GetPanelFromRecruitmentId(Guid recruitmentGuid)
    {
        return Repository.ReadPanelFromRecruitmentId(recruitmentGuid);
    }
}