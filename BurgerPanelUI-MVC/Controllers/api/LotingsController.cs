using BurgerPanelBL.ManagerInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;


[ApiController]
[Route("api/[controller]")]
public class LotingsController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;

    public LotingsController(IRecruitmentManager _recruitmentManager)
    {
        this._recruitmentManager = _recruitmentManager;
    }

    [HttpGet("/GetQuestionGroups/{recruitmentId}")]
    public IActionResult GetQuestionGroups(int recruitmentId)
    {
      /*var QuestionGroups = _recruitmentManager.GetQuestionGroupsFromRecruitentId(recruitmentId);*/
      var questiongroups = _recruitmentManager.GetDefaultQuestionGroups();
      
      return Ok(questiongroups);
    }
    
}