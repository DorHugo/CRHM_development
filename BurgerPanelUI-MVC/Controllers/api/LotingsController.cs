using BurgerPanelBL.ManagerInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace BurgerPanelUI_MVC.Controllers.api;


[ApiController]
[Route("/api/[controller]")]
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


    [HttpPost("/GetQuestionGroups/{recruitmentId}")]
    public IActionResult GetQuestionGroups(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Ongeldige RecruitmentId.");
        }
      var questiongroups = _questionGroupManager.GetQuestionGroupsByRecruitmentId(recruitmentGuid).First();
      var AmountRecruited = _codeManager.GetTotalAmountRecruited(questiongroups.RecruitmentId.ToString());
      var AmountLogedIn = _codeManager.GetTotalAmountLogedIn(questiongroups.RecruitmentId.ToString());
      var AmountParticapating = _codeManager.GetTotalAmountParticapating(questiongroups.RecruitmentId.ToString());;

      return Ok(questiongroups);
    }
    
}