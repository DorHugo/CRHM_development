
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain;
using Microsoft.Extensions.Configuration;

namespace BurgerPanelDAL.Seeders;
public class WebTextSeeder
{
    private readonly BurgerPanelDbContext _context;


    public WebTextSeeder(BurgerPanelDbContext context)
    {
        _context = context;
    }

    public async Task Seed()
    {
        var headTitle = new WebTextStorage("head.Title","Welkom bij het Platform voor Burgerpanels",WebPage.HomePage);
        var headBody = new WebTextStorage("head.Body","Ontdek, plan en organiseer moeiteloos burgerpanels om burgers te betrekken bij lokaal beleid en maatschappelijke vraagstukken.",WebPage.HomePage);

        var moreInfoTitle = new WebTextStorage("moreInfo.Title","Wat is een Burgerpanel",WebPage.HomePage);
        var moreInfoBody = new WebTextStorage("moreInfo.Body","Een burgerpanel brengt een diverse, gelote groep burgers samen om te delibereren en aanbevelingen te formuleren over specifieke beleidskwesties. Door burgers direct te betrekken, versterken we de democratie en zorgen we voor breed gedragen oplossingen. Panelleden worden geïnformeerd door experten en begeleid in hun discussies.",WebPage.HomePage);
        var moreInfoFooter = new WebTextStorage("moreInfo.Footer","Leer meer over Burgerpanels",WebPage.HomePage);

        var phaseTitle = new WebTextStorage("phase.Title","De Werking & Fases",WebPage.HomePage);
        var phaseBody = new WebTextStorage("phase.Body","Begrijp het volledige traject van een burgerpanel, van de initiële planning tot de communicatie van resultaten. We bieden een gedetailleerd overzicht van elke fase en de ondersteuning die ons platform biedt.",WebPage.HomePage);
        var phaseFooter = new WebTextStorage("phase.Footer","ontdek de fasen",WebPage.HomePage);
        
        var questionnaireTitle = new WebTextStorage("questionnaire.Title","Is een Burgerpanel Geschikt?",WebPage.HomePage);
        var questionnaireBody = new WebTextStorage("questionnaire.Body","Niet zeker of een burgerpanel de juiste aanpak is voor uw vraagstuk? Doorloop onze interactieve vragenlijst en krijg direct advies en inzicht of dit instrument past bij uw doelstellingen en context.",WebPage.HomePage);
        var questionnaireFooter = new WebTextStorage("questionnaire.Footer","Start de Vragenlijst",WebPage.HomePage);

        var footerTitle = new WebTextStorage("footer.Title","Klaar om te starten?",WebPage.HomePage);
        var footerBody = new WebTextStorage("footer.Body","Of u nu een gemeente, organisatie of geïnteresseerde burger bent, ons platform biedt de tools en informatie die u nodig heeft.",WebPage.HomePage);

        _context.WebTextStorages.AddRange(headTitle,headBody);
        _context.WebTextStorages.AddRange(moreInfoTitle,moreInfoBody,moreInfoFooter);
        _context.WebTextStorages.AddRange(phaseTitle,phaseBody,phaseFooter);
        _context.WebTextStorages.AddRange(questionnaireTitle,questionnaireBody,questionnaireFooter);
        _context.WebTextStorages.AddRange(footerTitle,footerBody);
        _context.SaveChanges();
    }

}