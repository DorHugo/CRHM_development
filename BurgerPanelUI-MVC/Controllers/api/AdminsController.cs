using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("{tenant}/api/[controller]")]
public class AdminsController : Controller
{
    private readonly IOptionManager _optionManager;
    private readonly IOrganizationManager _organizationManager;
    private readonly IWebTextStorageManager _webTextStorageManager;

    public AdminsController(IOrganizationManager organizationManager, IOptionManager optionManager,
        IWebTextStorageManager webTextStorageManager)
    {
        _organizationManager = organizationManager;
        _optionManager = optionManager;
        _webTextStorageManager = webTextStorageManager;
    }


    [HttpPost("UpdateQuestionnaire")]
    public async Task<IActionResult> UpdateQuestionnaire([FromBody] OrganizationQuestionDto dto)
    {
        var organizationQuestion =
            await _organizationManager.GetOrganizationQuestionByGuidAsync(dto.Id);

        organizationQuestion.QuestionText = dto.QuestionText;
        await _organizationManager.ChangeOrganizationQuestionAsync(organizationQuestion);
        dto.Options.ForEach(option =>
        {
            var organizationOption =
                _optionManager.GetOrganizationOptionByGuid(option.OptionId).GetAwaiter().GetResult();
            organizationOption.OptionText = option.OptionText;
            organizationOption.Weight = option.Weight;
            _optionManager.ChangeAsync(organizationOption);
        });

        return Ok();
    }

    [HttpPost("UpdateTekst")]
    public async Task<IActionResult> UpdateTekst([FromBody] IEnumerable<HomePageTextDto> dto)
    {
        IEnumerable<WebTextStorage> page = new WebTextStorage[] { };
        var homePageTextDtos = dto as HomePageTextDto[] ?? dto.ToArray();
        switch (homePageTextDtos.First().Page)
        {
            case "HomePage": page = await _webTextStorageManager.GetHomePageText(); break;
            case "PhasePage": page = await _webTextStorageManager.GetPhasePageText(); break;
        }

        foreach (var webTextStorage in homePageTextDtos)
        {
            var webTextStorages = page as WebTextStorage[] ?? page.ToArray();
            var text = webTextStorages.SingleOrDefault(hpt => hpt.NameId == webTextStorage.NameId);

            if (text == null) continue;
            text.Tekst = webTextStorage.Body;
            await _webTextStorageManager.ChangeAsync(text);
        }

        return Ok();
    }
}