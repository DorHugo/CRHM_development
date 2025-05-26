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
        var headTitle = new WebTextStorage("head.Title", "Welkom bij het Platform voor Burgerpanels", WebPage.HomePage);
        var headBody = new WebTextStorage("head.Body",
            "Ontdek, plan en organiseer moeiteloos burgerpanels om burgers te betrekken bij lokaal beleid en maatschappelijke vraagstukken.",
            WebPage.HomePage);

        var moreInfoTitle = new WebTextStorage("moreInfo.Title", "Wat is een Burgerpanel", WebPage.HomePage);
        var moreInfoBody = new WebTextStorage("moreInfo.Body",
            "Een burgerpanel brengt een diverse, gelote groep burgers samen om te delibereren en aanbevelingen te formuleren over specifieke beleidskwesties. Door burgers direct te betrekken, versterken we de democratie en zorgen we voor breed gedragen oplossingen. Panelleden worden geïnformeerd door experten en begeleid in hun discussies.",
            WebPage.HomePage);
        var moreInfoFooter = new WebTextStorage("moreInfo.Footer", "Leer meer over Burgerpanels", WebPage.HomePage);

        var phaseTitle = new WebTextStorage("phase.Title", "De Werking & Fases", WebPage.HomePage);
        var phaseBody = new WebTextStorage("phase.Body",
            "Begrijp het volledige traject van een burgerpanel, van de initiële planning tot de communicatie van resultaten. We bieden een gedetailleerd overzicht van elke fase en de ondersteuning die ons platform biedt.",
            WebPage.HomePage);
        var phaseFooter = new WebTextStorage("phase.Footer", "ontdek de fasen", WebPage.HomePage);

        var questionnaireTitle =
            new WebTextStorage("questionnaire.Title", "Is een Burgerpanel Geschikt?", WebPage.HomePage);
        var questionnaireBody = new WebTextStorage("questionnaire.Body",
            "Niet zeker of een burgerpanel de juiste aanpak is voor uw vraagstuk? Doorloop onze interactieve vragenlijst en krijg direct advies en inzicht of dit instrument past bij uw doelstellingen en context.",
            WebPage.HomePage);
        var questionnaireFooter = new WebTextStorage("questionnaire.Footer", "Start de Vragenlijst", WebPage.HomePage);

        var footerTitle = new WebTextStorage("footer.Title", "Klaar om te starten?", WebPage.HomePage);
        var footerBody = new WebTextStorage("footer.Body",
            "Of u nu een gemeente, organisatie of geïnteresseerde burger bent, ons platform biedt de tools en informatie die u nodig heeft.",
            WebPage.HomePage);

        _context.WebTextStorages.AddRange(headTitle, headBody);
        _context.WebTextStorages.AddRange(moreInfoTitle, moreInfoBody, moreInfoFooter);
        _context.WebTextStorages.AddRange(phaseTitle, phaseBody, phaseFooter);
        _context.WebTextStorages.AddRange(questionnaireTitle, questionnaireBody, questionnaireFooter);
        _context.WebTextStorages.AddRange(footerTitle, footerBody);
        _context.SaveChanges();

        var introTitle = new WebTextStorage("platformUitleg.intro.Title", "Starten met uw Burgerpanel", WebPage.PhasePage);
        var introBody = new WebTextStorage("platformUitleg.intro.Body", "Voordat u de diepte in duikt met de specifieke fasen van een burgerpanel, is het essentieel om een solide basis te leggen. Dit betekent het helder definiëren van de doelstellingen van uw panel, het vaststellen van de scope, het budget, en het samenstellen van een kernteam dat het proces zal begeleiden. Een goede voorbereiding van uw organisatie en het panelontwerp is de sleutel tot succes. Pas daarna kunt u effectief door de onderstaande fasen navigeren.", WebPage.PhasePage);
       
        var phasesMainTitle = new WebTextStorage("platformUitleg.phases.MainTitle", "De Fases van een Burgerpanel", WebPage.PhasePage);

        var phase1Title = new WebTextStorage("platformUitleg.phase1.Title", "Fase 1: Rekrutering", WebPage.PhasePage);
        var phase1Body = new WebTextStorage("platformUitleg.phase1.Body", "Lorem ipsum dolor sit amet, consectetur adipiscing elit...", WebPage.PhasePage);
        var phase1BodyExtra = new WebTextStorage("platformUitleg.phase1.Body.Extra", "Curabitur pretium tincidunt lacus. Nulla gravida orci a odio...", WebPage.PhasePage);

        var phase2Title = new WebTextStorage("platformUitleg.phase2.Title", "Fase 2: Informatievoorziening Project", WebPage.PhasePage);
        var phase2Body = new WebTextStorage("platformUitleg.phase2.Body", "Lorem ipsum dolor sit amet, consectetur adipiscing elit...", WebPage.PhasePage);
        var phase2BodyExtra = new WebTextStorage("platformUitleg.phase2.Body.Extra", "Viverra maecenas accumsan lacus vel facilisis volutpat est...", WebPage.PhasePage);

        var phase3Title = new WebTextStorage("platformUitleg.phase3.Title", "Fase 3: Faciliteren van Bijeenkomsten", WebPage.PhasePage);
        var phase3Body = new WebTextStorage("platformUitleg.phase3.Body", "Lorem ipsum dolor sit amet, consectetur adipiscing elit...", WebPage.PhasePage);
        var phase3BodyExtra = new WebTextStorage("platformUitleg.phase3.Body.Extra", "Amet tellus cras adipiscing enim eu turpis...", WebPage.PhasePage);

        var phase4Title = new WebTextStorage("platformUitleg.phase4.Title", "Fase 4: Reflecteren en Opvolging", WebPage.PhasePage);
        var phase4Body = new WebTextStorage("platformUitleg.phase4.Body", "Lorem ipsum dolor sit amet, consectetur adipiscing elit...", WebPage.PhasePage);
        var phase4BodyExtra = new WebTextStorage("platformUitleg.phase4.Body.Extra", "Eu sem integer vitae justo eget magna fermentum...", WebPage.PhasePage);
        
        _context.WebTextStorages.AddRange(introTitle,introBody,phasesMainTitle);
        _context.WebTextStorages.AddRange(phase1Title,phase1Body,phase1BodyExtra);
        _context.WebTextStorages.AddRange(phase2Title,phase2Body,phase2BodyExtra);
        _context.WebTextStorages.AddRange(phase3Title,phase3Body,phase3BodyExtra);
        _context.WebTextStorages.AddRange(phase4Title,phase4Body,phase4BodyExtra);
        _context.SaveChanges();

    }
}