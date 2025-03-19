using BurgerPanelBL.ManagerInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace BurgerPanelUI_MVC.Controllers.api;


[ApiController]
[Route("api/[controller]")]
public class LotingsController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IQuestionGroupManager _questionGroupManager;

    public LotingsController(IRecruitmentManager recruitmentManager,IQuestionGroupManager questionGroupManager)
    {
        _recruitmentManager = recruitmentManager;
        _questionGroupManager = questionGroupManager;
    }
    
    //TODO : ALL DE IMPLEMTATIE VOOR HET INLADEN ENZO VAN VRAGEN


    [HttpGet("/GetQuestionGroups/{recruitmentId}")]
    public IActionResult GetQuestionGroups(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Ongeldige RecruitmentId.");
        }
      var questiongroups = _questionGroupManager.GetQuestionGroupsByRecruitmentId(recruitmentGuid);
      var AmountRecruited = 0;
      var AmountLogedIn = 0;
      var AmountParticapating = 0;

      return Ok(questiongroups);
    }
    
}