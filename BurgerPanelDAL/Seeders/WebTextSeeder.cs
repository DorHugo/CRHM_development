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

    public void Seed()
    {
        var headTitle = new WebTextStorage("head.Title", "Welkom bij het Platform voor Burgerpanels", WebPage.HomePage);
        var headBody = new WebTextStorage("head.Body",
            "Ontdek, plan en organiseer moeiteloos burgerpanels om burgers te betrekken bij lokaal beleid en maatschappelijke vraagstukken.",
            WebPage.HomePage);

        var moreInfoTitle = new WebTextStorage("moreInfo.Title", "Wat is een Burgerpanel?", WebPage.HomePage);
        var moreInfoBody = new WebTextStorage("moreInfo.Body",
            "Een burgerpanel brengt een diverse, representatieve groep burgers samen om te delibereren en aanbevelingen te formuleren over specifieke beleidskwesties. Door burgers direct te betrekken, versterken we de democratie en zorgen we voor breed gedragen oplossingen. Panelleden worden geïnformeerd door experts en begeleid in hun discussies.",
            WebPage.HomePage);
        var moreInfoFooter = new WebTextStorage("moreInfo.Footer", "Meer informatie over burgerpanels", WebPage.HomePage);

        var phaseTitle = new WebTextStorage("phase.Title", "Werking & Fasering", WebPage.HomePage);
        var phaseBody = new WebTextStorage("phase.Body",
            "Ontdek het volledige traject van een burgerpanel, van de initiële planning tot de communicatie van resultaten. Wij bieden een gedetailleerd overzicht van elke fase en de ondersteuning die ons platform biedt.",
            WebPage.HomePage);
        var phaseFooter = new WebTextStorage("phase.Footer", "Ontdek de fasen", WebPage.HomePage);

        var questionnaireTitle = new WebTextStorage("questionnaire.Title", "Is een burgerpanel geschikt voor u?", WebPage.HomePage);
        var questionnaireBody = new WebTextStorage("questionnaire.Body",
            "Twijfelt u of een burgerpanel de juiste aanpak is voor uw vraagstuk? Doorloop onze interactieve vragenlijst en ontvang direct advies over de geschiktheid van dit instrument voor uw doelstellingen en context.",
            WebPage.HomePage);
        var questionnaireFooter = new WebTextStorage("questionnaire.Footer", "Start de vragenlijst", WebPage.HomePage);

        var footerTitle = new WebTextStorage("footer.Title", "Klaar om te beginnen?", WebPage.HomePage);
        var footerBody = new WebTextStorage("footer.Body",
            "Of u nu een gemeente, organisatie of geïnteresseerde burger bent, ons platform biedt alle tools en informatie die u nodig heeft.",
            WebPage.HomePage);

        _context.WebTextStorages.AddRange(headTitle, headBody);
        _context.WebTextStorages.AddRange(moreInfoTitle, moreInfoBody, moreInfoFooter);
        _context.WebTextStorages.AddRange(phaseTitle, phaseBody, phaseFooter);
        _context.WebTextStorages.AddRange(questionnaireTitle, questionnaireBody, questionnaireFooter);
        _context.WebTextStorages.AddRange(footerTitle, footerBody);
        _context.SaveChanges();

        var introTitle = new WebTextStorage("platformUitleg.intro.Title", "Aan de slag met uw burgerpanel", WebPage.PhasePage);
        var introBody = new WebTextStorage("platformUitleg.intro.Body", 
            "Voordat u start met de specifieke fasen van een burgerpanel, is het essentieel om een stevige basis te leggen. Dit betekent het helder definiëren van uw doelstellingen, het vaststellen van de scope, het budget en het samenstellen van een kernteam dat het proces begeleidt. Een goede voorbereiding van uw organisatie en het panelontwerp is de sleutel tot succes. Pas daarna kunt u effectief door de onderstaande fasen navigeren.", 
            WebPage.PhasePage);
       
        var phasesMainTitle = new WebTextStorage("platformUitleg.phases.MainTitle", "De fasen van een burgerpanel", WebPage.PhasePage);

        var phase1Title = new WebTextStorage("platformUitleg.phase1.Title", "Fase 1: Werving", WebPage.PhasePage);
        var phase1Body = new WebTextStorage("platformUitleg.phase1.Body", 
            "Het hart van een burgerpanel zijn de deelnemers! In deze fase nodigt u burgers uit om deel te nemen aan het panel op basis van door u vastgestelde criteria.", 
            WebPage.PhasePage);
        var phase1BodyExtra = new WebTextStorage("platformUitleg.phase1.Body.Extra", 
            "Wij maken dit proces eenvoudig voor u! Ons platform biedt alle benodigde tools om potentiële deelnemers te bereiken en uit te nodigen.", 
            WebPage.PhasePage);

        var phase2Title = new WebTextStorage("platformUitleg.phase2.Title", "Fase 2: Informatievoorziening", WebPage.PhasePage);
        var phase2Body = new WebTextStorage("platformUitleg.phase2.Body", 
            "In deze fase creëert u een publieke projectpagina waar geïnteresseerden alle informatie over uw panel kunnen vinden.", 
            WebPage.PhasePage);
        var phase2BodyExtra = new WebTextStorage("platformUitleg.phase2.Body.Extra", 
            "Wij ondersteunen u hierbij door een complete projectpagina aan te bieden. Via ons platform kunt u berichten plaatsen, een tijdlijn van evenementen aanmaken en verslagen publiceren - allemaal zichtbaar op de projectpagina.", 
            WebPage.PhasePage);

        var phase3Title = new WebTextStorage("platformUitleg.phase3.Title", "Fase 3: Organisatie van bijeenkomsten", WebPage.PhasePage);
        var phase3Body = new WebTextStorage("platformUitleg.phase3.Body", 
            "In deze fase organiseert u bijeenkomsten waar panelleden informatie ontvangen, met elkaar in discussie gaan en aanbevelingen kunnen formuleren.", 
            WebPage.PhasePage);
        var phase3BodyExtra = new WebTextStorage("platformUitleg.phase3.Body.Extra", 
            "Ons platform ondersteunt u bij het plannen van bijeenkomsten, het vastleggen van aanbevelingen en het publiceren van resultaten. Alles wordt overzichtelijk weergegeven op de projectpagina.", 
            WebPage.PhasePage);

        var phase4Title = new WebTextStorage("platformUitleg.phase4.Title", "Fase 4: Evaluatie en vervolg", WebPage.PhasePage);
        var phase4Body = new WebTextStorage("platformUitleg.phase4.Body", 
            "In deze fase evalueert u het verloop van het burgerpanel en verzamelt u feedback van de deelnemers.", 
            WebPage.PhasePage);
        var phase4BodyExtra = new WebTextStorage("platformUitleg.phase4.Body.Extra", 
            "Wij bieden een uitgebreide enquêtetool waarmee u feedback kunt verzamelen bij uw panelleden. Prefereert u een ander enquêtesysteem? Geen probleem - u kunt nog steeds gebruikmaken van onze mailingfunctionaliteit.", 
            WebPage.PhasePage);
        
        _context.WebTextStorages.AddRange(introTitle, introBody, phasesMainTitle);
        _context.WebTextStorages.AddRange(phase1Title, phase1Body, phase1BodyExtra);
        _context.WebTextStorages.AddRange(phase2Title, phase2Body, phase2BodyExtra);
        _context.WebTextStorages.AddRange(phase3Title, phase3Body, phase3BodyExtra);
        _context.WebTextStorages.AddRange(phase4Title, phase4Body, phase4BodyExtra);
        _context.SaveChanges();
    }
}