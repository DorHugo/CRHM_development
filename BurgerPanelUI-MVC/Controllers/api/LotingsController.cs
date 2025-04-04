using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.Tokens;

namespace BurgerPanelUI_MVC.Controllers.api;


[ApiController]
[Route("api/[controller]")]
public class LotingsController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IQuestionGroupManager _questionGroupManager;
    private readonly ICodeManager _codeManager;
    private readonly UserManager _userManager;
    private readonly IPanelManager _panelManager;

    public LotingsController(IRecruitmentManager recruitmentManager,IQuestionGroupManager questionGroupManager,
        ICodeManager codeManager, UserManager userManager, IPanelManager panelManager)
    {
        _recruitmentManager = recruitmentManager;
        _questionGroupManager = questionGroupManager;
        _codeManager = codeManager;
        _userManager = userManager;
        _panelManager = panelManager;
    }
    

    
    [HttpGet("GetQuestionGroups/{recruitmentId}")]
    public async Task<IActionResult> GetQuestionGroups(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Ongeldige RecruitmentId.");
        }
        
        var questiongroups = _questionGroupManager.GetQuestionGroupsByRecruitmentId(recruitmentGuid);
        
        return Ok(questiongroups.Select(q => new LotingDto()
        {
            LotingId = q.QuestionGroupId.ToString(),
            Name = q.Name,
            AantalDeelnemers = q.Codes.Where(c => c.Participating).Count(),
            AantalNietAangemeld = q.Codes.Where(c => !(c.SignedUp)).Count(),
            AantalAfgewezen = q.Codes.Where(c => c.SignedUp && (!c.Participating)).Count(),
        }));
    }
    
    [HttpGet("GetAllUsedQuestions/{recruitmentId}")]
    public async Task<IActionResult> GetAllUsedQuestions(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Ongeldige RecruitmentId.");
        }
        return Ok();
    }
    [HttpPost("startFinalLoting/{recruitmentId}")]
    public async Task<IActionResult> startFinalLoting(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Ongeldige RecruitmentId.");
        } 

        List<string> questionGroupIds = new List<string>();
        
        var questiongroups = _questionGroupManager.GetQuestionGroupsByRecruitmentId(recruitmentGuid);
        var recruitmentSize = await _recruitmentManager.GetByIdAsync(recruitmentGuid);
         
        foreach (var questionGroup in questiongroups)
        {
            var amountForThatgroup = (recruitmentSize.SizeOfRecruitment * (questionGroup.Percentage / 100.0))/10;
            var amountParticipating = questionGroup.Codes.Where(c => c.Participating).Count();
            if (amountParticipating < amountForThatgroup)
                questionGroupIds.Add(questionGroup.QuestionGroupId.ToString());
        }

        if (!questionGroupIds.IsNullOrEmpty())
            return BadRequest(questionGroupIds);
        
        foreach (var codes in questiongroups)
        {
            var amountForThatgroup = (recruitmentSize.SizeOfRecruitment * (codes.Percentage / 100.0))/10;
            var randomItems = codes.Codes.Where(c => c.Participating).OrderBy(x => Guid.NewGuid()).Take((int)amountForThatgroup).ToList();

            foreach (var code in randomItems)
            {
                var user = await _userManager.GetUserByCode(code);
                var result = await _userManager.AddToRoleAsync(user,
                    "PanelLid");
                if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
                var panel = _recruitmentManager.GetPanelFromRecruitmentId(recruitmentGuid);
                var PanelParticipant = new PanelParticipant(false,user,panel.Panel);
                var panels = _panelManager.AddUserToPanel(PanelParticipant,panel.Panel);
            }
        }
        
        
        return Ok();
    }
    
}