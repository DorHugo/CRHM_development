using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace BurgerPanelBL.ManagerImplementations;

public class RecruitmentManager : BaseManager<Recruitment, IRecruitmentRepository>, IRecruitmentManager
{
    private readonly IEmailSender _emailSender;
    private readonly UserManager _userManager;

    public RecruitmentManager(IRecruitmentRepository repository, UserManager userManager, IEmailSender emailSender) :
        base(repository)
    {
        _userManager = userManager;
        _emailSender = emailSender;
    }

    public List<Code> GenerateCodes(int? amount, QuestionGroup group)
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
        }

        return codes;
    }

    public Recruitment? GetRecruitmentWithPanel(Guid userId)
    {
        return Repository.ReadRecruitmentWithPanel(userId);
    }

    public QuestionGroup GetDefaultQuestionGroups()
    {
        return Repository.ReadDefaultQuestionGroups();
    }

    public void SendMailsTooSelectedParticipants(Recruitment recruitment)
    {
        foreach (var participant in recruitment.Panel.Participants)
            if (participant.User.Email != null)
                _emailSender.SendEmailAsync(participant.User.Email,
                    $"You have been selected too participate in the panel about {recruitment.Panel.Topic}!",
                    "Congratulations, you will get more details in 1 - 2 weeks. If you are not available, please contact the organisator of this panel.");
    }

    public Recruitment GetRecruitment()
    {
        return Repository.ReadRecruitment();
    }

    public Recruitment GetExtraQuestionFromRecruitmentId(Guid result)
    {
        return Repository.ReadExtraQuestionFromRecruitmentId(result);
    }

    public Task<Recruitment?> GetRecruitmentFromCode(string code)
    {
        return Repository.ReadRecruitmentFromCode(code);
    }

    public Recruitment GetPanelFromRecruitmentId(Guid recruitmentGuid)
    {
         return Repository.ReadPanelFromRecruitmentId(recruitmentGuid);
    }
}