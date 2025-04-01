using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace BurgerPanelUI_MVC.Controllers.api;


[ApiController]
[Route("api/[controller]")]
public class LotingsController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IQuestionGroupManager _questionGroupManager;
    private readonly ICodeManager _codeManager;

    public LotingsController(IRecruitmentManager recruitmentManager,IQuestionGroupManager questionGroupManager,
        ICodeManager codeManager)
    {
        _recruitmentManager = recruitmentManager;
        _questionGroupManager = questionGroupManager;
        _codeManager = codeManager;
    }
    
    //TODO : ALL DE IMPLEMTATIE VOOR HET INLADEN ENZO VAN VRAGEN


    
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
            AantalNietAangemeld = q.Codes.Where(c => !(c.SignenUp)).Count(),
            AantalAfgewezen = q.Codes.Where(c => c.SignenUp && (!c.Participating)).Count(),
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
    
}