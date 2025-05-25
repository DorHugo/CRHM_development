using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("{tenant}/api/[controller]")]
public class AdminsController : Controller
{
    private readonly IOrganizationManager _organizationManager;
    private readonly IOptionManager _optionManager;

    public AdminsController(IOrganizationManager organizationManager, IOptionManager optionManager)
    {
        _organizationManager = organizationManager;
        _optionManager = optionManager;
    }


    [HttpPost("UpdateQuestionnaire")]
    public async Task<IActionResult> UpdateQuestionnaire([FromBody]OrganizationQuestionDto dto)
    {
        var organizationQuestion =
            await _organizationManager.GetOrganizationQuestionByGuidAsync(dto.Id);
        
        organizationQuestion.QuestionText = dto.QuestionText;
        _organizationManager.ChangeOrganizationQuestionAsync(organizationQuestion);
        dto.Options.ForEach(option =>
        {
            var organizationOption = _optionManager.GetOrganizationOptionByGuid(option.OptionId).GetAwaiter().GetResult();
            organizationOption.OptionText = option.OptionText;
            organizationOption.Weight = option.Weight; 
            _optionManager.ChangeAsync(organizationOption);
        });
        
        return Ok();
    }
    
}