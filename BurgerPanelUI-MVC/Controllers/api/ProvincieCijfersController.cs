using BurgerPanelBL.ProvinciesInCijfersApi;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("{tenant}/api/[controller]")]
public class ProvincieCijfersController : Controller
{
    private readonly IProvincieInCijfersApiClient _client;

    public ProvincieCijfersController(IProvincieInCijfersApiClient provincieInCijfersApiClient)
    {
        _client = provincieInCijfersApiClient;
    }

    [HttpPost("CheckAlsGemeenteBestaat/{GemeentNaam}")]
    public IActionResult GetGemeentes(string gemeentNaam)
    {
        var gemeentes = _client.GetGemeentes().GetAwaiter().GetResult();

        var gemeente = gemeentes.FirstOrDefault(g => g.Name.Equals(gemeentNaam, StringComparison.OrdinalIgnoreCase));

        return Ok();
    }

    [HttpGet("api/provinciesincijfers/{gemeenteCode}")]
    public async Task<ActionResult<ProvincieInCijfersDto>> GetAllStatsByGemeente(string gemeenteCode,
        CancellationToken cancellationToken)
    {
        var gemeentes = await _client.GetGemeentes(cancellationToken);

        // Check of de code voorkomt
        if (!gemeentes.Any(g => g.ExternalCode == gemeenteCode))
            return NotFound($"Gemeente met code '{gemeenteCode}' werd niet gevonden.");

        var data = new ProvincieInCijfersDto
        {
            CollectiveHouseholdMember =
                await _client.GetCollectiveHouseholdMemberByGemeenteAsync(gemeenteCode, cancellationToken),
            OtherPersonInHousehold =
                await _client.GetOtherPersonInHouseholdByGemeenteAsync(gemeenteCode, cancellationToken),
            ResidentOtherPerson = await _client.GetResidentOtherPersonByGemeenteAsync(gemeenteCode, cancellationToken),
            ChildWithUnmarriedCouple =
                await _client.GetChildWithUnmarriedCoupleByGemeenteAsync(gemeenteCode, cancellationToken),
            UnmarriedWithoutChildren =
                await _client.GetUnmarriedWithoutChildrenByGemeenteAsync(gemeenteCode, cancellationToken),
            UnmarriedWithChildren =
                await _client.GetUnmarriedWithChildrenByGemeenteAsync(gemeenteCode, cancellationToken),
            ChildAtMarriedCouple =
                await _client.GetChildAtMarriedCoupleByGemeenteAsync(gemeenteCode, cancellationToken),
            MarriedWithoutChildren =
                await _client.GetMarriedWithoutChildrenByGemeenteAsync(gemeenteCode, cancellationToken),
            MarriedWithChildren = await _client.GetMarriedWithChildrenByGemeenteAsync(gemeenteCode, cancellationToken),
            ChildrenWithSingleParent =
                await _client.GetChildrenWithSingleParentByGemeenteAsync(gemeenteCode, cancellationToken),
            SingleParentHouseholds =
                await _client.GetSingleParentHouseholdsByGemeenteAsync(gemeenteCode, cancellationToken),
            AloneLivingHouseholds =
                await _client.GetAloneLivingHouseholdsByGemeenteAsync(gemeenteCode, cancellationToken),
            Age0To19 = await _client.GetAge0To19ByGemeenteAsync(gemeenteCode, cancellationToken),
            Age20To39 = await _client.GetAge20To39ByGemeenteAsync(gemeenteCode, cancellationToken),
            Age40To59 = await _client.GetAge40To59ByGemeenteAsync(gemeenteCode, cancellationToken),
            Age60To79 = await _client.GetAge60To79ByGemeenteAsync(gemeenteCode, cancellationToken),
            Age80Plus = await _client.GetAge80PlusByGemeenteAsync(gemeenteCode, cancellationToken),
            NonEuHeritage = await _client.GetNonEuHeritageByGemeenteAsync(gemeenteCode, cancellationToken),
            EuHeritage = await _client.GetEuHeritageByGemeenteAsync(gemeenteCode, cancellationToken),
            BelgianHeritage = await _client.GetBelgianHeritageByGemeenteAsync(gemeenteCode, cancellationToken),
            NietEuropeseNationaliteit =
                await _client.GetNietEuropeseNationaliteitAsync(gemeenteCode, cancellationToken),
            EuropeseNationaliteit = await _client.GetEuropeseNationaliteitAsync(gemeenteCode, cancellationToken),
            NietBelgischeNationaliteit =
                await _client.GetNietBelgischeNationaliteitAsync(gemeenteCode, cancellationToken),
            BelgischeNationaliteit = await _client.GetBelgischeNationaliteitAsync(gemeenteCode, cancellationToken),
            AmountOfResidents = await _client.GetAmountOfResidentsInGemeente(gemeenteCode, cancellationToken),
            AmountOfMenAndWomen = await _client.GetAmountOfMenAndWomenInGemeente(gemeenteCode, cancellationToken)
        };

        return Ok(data);
    }
}