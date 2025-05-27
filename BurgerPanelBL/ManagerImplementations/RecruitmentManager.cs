using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace BurgerPanelBL.ManagerImplementations;

public class RecruitmentManager(
    IRecruitmentRepository repository,
    IEmailSender emailSender,
    IQuestionManager questionManager,
    IOptionRepository optionRepository,
    ICodeManager codeManager
)
    : BaseManager<Recruitment, IRecruitmentRepository>(repository), IRecruitmentManager
{
    /// <summary>
    ///     generates a select amount of codes for a questiongroup
    /// </summary>
    /// <param name="amount"></param>
    /// <param name="group"></param>
    /// <returns>Whether the codes were successfully generated</returns>
    public async Task<bool> GenerateCodesAsync(int? amount, QuestionGroup group)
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

                codes.Add(new Code(group, code)
                {
                    SignedUp = false,
                    Participating = false,
                    GroupId = group.QuestionGroupId
                });
            }

            await codeManager.AddBatchAsync(codes);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    ///     Gets the recruitment with the panel for a user
    /// </summary>
    /// <param name="userId"></param>
    /// <returns>A recruitment (nullable)</returns>
    public Task<Recruitment?> GetRecruitmentWithPanelFromUser(Guid userId)
    {
        return Repository.ReadRecruitmentWithPanelByUserAsync(userId);
    }

    /// <summary>
    ///     Sends a mail to the selected participants
    /// </summary>
    /// <param name="recruitment"></param>
    /// <param name="subject"></param>
    /// <param name="body"></param>
    public void SendMailsTooSelectedParticipants(Recruitment recruitment, string subject, string body)
    {
        foreach (var participant in recruitment.Panel!.Participants)
            if (participant.User.Email != null)
                emailSender.SendEmailAsync(participant.User.Email,
                    subject, body);
    }

    /// <summary>
    ///     Gets a recruitment with its panel
    /// </summary>
    /// <param name="id"></param>
    /// <returns>A recruitment</returns>
    public Recruitment GetRecruitmentWithPanel(Guid id = default)
    {
        return Repository.ReadRecruitmentWithPanel(id);
    }

    /// <summary>
    ///     Gets the extra questions for a recruitment
    /// </summary>
    /// <param name="result"></param>
    /// <returns>A recruitment with the extra questions</returns>
    public Task<Recruitment?> GetExtraQuestionFromRecruitmentId(Guid result)
    {
        return Repository.ReadExtraQuestionFromRecruitmentIdAsync(result);
    }

    /// <summary>
    ///     Gets the questionGroups from a recruitment
    /// </summary>
    /// <param name="recruitmentId"></param>
    /// <returns>An IEnumerable of questionGroup</returns>
    public Task<IEnumerable<QuestionGroup>> GetQuestionGroupsByRecruitmentId(Guid recruitmentId)
    {
        return Repository.ReadQuestionGroupsByRecruitmentIdAsync(recruitmentId);
    }

    /// <summary>
    ///     Adds the answers to an extra question
    /// </summary>
    /// <param name="user"></param>
    /// <param name="answers"></param>
    public async void AddAnswersTooExtraQuestion(UserClass user, Dictionary<string, string> answers)
    {
        try
        {
            foreach (var questionAndAnswer in answers)
            {
                var questionIdString = questionAndAnswer.Key;
                var answerIdString = questionAndAnswer.Value;
                var question = await questionManager.GetByIdAsync(Guid.TryParse(questionIdString, out var questionId)
                    ? questionId
                    : Guid.Empty);
                question!.Choices.Add(Guid.TryParse(user.Id, out var userId) ? userId : Guid.Empty,
                    await optionRepository.ReadByIdAsync(Guid.TryParse(answerIdString, out var answerId)
                        ? answerId
                        : Guid.Empty) ?? throw new InvalidOperationException());
                await questionManager.ChangeAsync(question);
            }
        }
        catch (Exception)
        {
            //TODO implement logger
            // ignored
        }
    }

    /// <summary>
    ///     Gets the recruitment for a code
    /// </summary>
    /// <param name="code"></param>
    /// <returns>A recruitment (nullable)</returns>
    public Task<Recruitment?> GetRecruitmentFromCode(string code)
    {
        return Repository.ReadRecruitmentFromCodeAsync(code);
    }

    /// <summary>
    ///     Gets the current size of the recruitment
    /// </summary>
    /// <param name="recruitmentGuid"></param>
    /// <returns>The current size of a recruitment</returns>
    public async Task<int> GetCurrentSizeOfRecruitmentAsync(Guid recruitmentGuid)
    {
        var questiongroups = await Repository.ReadQuestionGroupsByRecruitmentIdAsync(recruitmentGuid);
        var totalCurrentSize = 0;
        foreach (var questiongroup in questiongroups)
            totalCurrentSize += questiongroup.Codes.Count(c => c.Participating);
        return totalCurrentSize;
    }

    /// <summary>
    ///     Gets the recruitment for a panel id with codes
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A recruitment (nullable)</returns>
    public Task<Recruitment?> GetRecruitmentFromPanelIdWithCodes(Guid panelId)
    {
        return Repository.ReadRecruitmentFromPanelIdWithCodes(panelId);
    }

    /// <summary>
    ///     Gets the recruitment with its panel and its participants
    /// </summary>
    /// <param name="recruitmentId"></param>
    /// <returns>A recruitment (nullable)</returns>
    public Task<Recruitment?> GetRecruitmentWithPanelAndParticipants(Guid recruitmentId)
    {
        return Repository.ReadRecruitmentWithPanelAndParticipants(recruitmentId);
    }

    /// <summary>
    ///     Gets a recruitment with its questionGroups
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A recruitment (nullable)</returns>
    public Task<Recruitment?> GetRecruitmentWithQuestionGroupsFromPanelId(Guid panelId)
    {
        return Repository.ReadRecruitmentWithQuestionGroupsFromPanelId(panelId);
    }

    /// <summary>
    ///     Gets the panel from the recruitment id
    /// </summary>
    /// <param name="recruitmentGuid"></param>
    /// <returns>A recruitment (nullable)</returns>
    public Task<Recruitment?> GetPanelFromRecruitmentId(Guid recruitmentGuid)
    {
        return Repository.ReadPanelFromRecruitmentId(recruitmentGuid);
    }
}