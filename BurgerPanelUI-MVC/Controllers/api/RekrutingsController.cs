using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;
[ApiController]
[Route("api/Rekrutings")]
public class RekrutingsController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly BurgerPanelDbContext _context;

    public RekrutingsController(IRecruitmentManager recruitmentManager, BurgerPanelDbContext context)
    {
        _recruitmentManager = recruitmentManager;
        _context = context;
    }

    [HttpPost("NewQuestion")]
    public async Task<ActionResult<Question>> NewQuestion(List<QuestionDto>? questions)
    {
        
        if (questions == null)
        {
            return BadRequest();
        }
        return Ok();
    }

    [HttpPost("GenerateCodes")]
    public async Task<ActionResult<List<string>>>  GenerateCodes(int amount, QuestionGroup group)
    {
        var result = _recruitmentManager.GenerateCode(amount, group);
        
        return Ok(result);
    }
    
    [HttpPost("AddQuestionGroup")]
    public async Task<IActionResult> AddQuestionGroup(QuestionGroupDto dto)
    {
        if (string.IsNullOrEmpty(dto.Name))return BadRequest("Naam is required");

        var questionGroup = new QuestionGroup
        {
            Name = dto.Name
        };
        
        _context.QuestionGroups.Add(questionGroup);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(AddQuestionGroup), new { id = questionGroup.QuestionGroupId }, questionGroup);
    }
}