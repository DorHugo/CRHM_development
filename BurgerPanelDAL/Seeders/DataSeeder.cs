using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using Microsoft.Extensions.Configuration;

namespace BurgerPanelDAL.Seeders;

public class DataSeeder
{
    private readonly BurgerPanelDbContext _context;


    public DataSeeder(BurgerPanelDbContext context)
    {
        _context = context;
    }


    //TODO implement criteria
    public async Task Seed(IConfiguration config)
    {
        var tenantId = config["AvailableTenants:Tenants:0:Id"] ?? throw new ArgumentNullException("TenantId is null");

        await _context.Tenants.AddAsync(new Tenant(tenantId, tenantId));

        #region DefaultQuestions

        List<Question> defaultQuestions = new List<Question>();

        #region Geslacht

        var options = new List<Option>();
        options.Add(new Option("Man", 1));
        options.Add(new Option("Vrouw", 2));
        var defaultQuestion1 = new Question("Geslacht", options, null);
        _context.Questions.Add(defaultQuestion1);
        defaultQuestions.Add(defaultQuestion1);

        #endregion

        #region Huidige nationaliteit

        options = new List<Option>();
        options.Add(new Option("Belgische", 1));
        options.Add(new Option("niet-belgische(EU nationaliteit)", 2));
        options.Add(new Option("niet-belgische(niet EU nationaliteit)", 3));

        var defaultQuestion2 = new Question("Huidige nationaliteit", options, null);
        _context.Questions.Add(defaultQuestion2);
        defaultQuestions.Add(defaultQuestion2);

        #endregion

        #region Geboorte nationaliteit

        options = new List<Option>();
        options.Add(new Option("Belgische", 1));
        options.Add(new Option("niet-belgische(EU nationaliteit)", 2));
        options.Add(new Option("niet-belgische(niet EU nationaliteit)", 3));
        var defaultQuestion3 = new Question("Geboorte nationaliteit", options, null);
        _context.Questions.Add(defaultQuestion3);
        defaultQuestions.Add(defaultQuestion3);

        #endregion

        #region Herkomst

        options = new List<Option>();
        options.Add(new Option("Belgische", 1));
        options.Add(new Option("niet-belgische(EU nationaliteit)", 2));
        options.Add(new Option("niet-belgische(niet EU nationaliteit)", 3));

        var defaultQuestion4 = new Question("Herkomst", options, null);
        _context.Questions.Add(defaultQuestion4);
        defaultQuestions.Add(defaultQuestion4);

        #endregion

        #region Positie in huishouden

        options = new List<Option>();
        options.Add(new Option("alleenwoned", 1));
        options.Add(new Option("aleenstaande ouder kind bij alleenstaande", 2));
        options.Add(new Option("ouder gehuwd zonder kinderen", 3));
        options.Add(new Option("kind bij gehuwd paar", 4));
        options.Add(new Option("ongehuwd samenwonend met kind(eren)", 4));
        options.Add(new Option("ongehuwd samenwonend zonder kind(eren)", 5));
        options.Add(new Option("kind bij ongehuwd samenwonend paar", 6));
        options.Add(new Option("inwonende andere persoon andere persoon", 7));

        var defaultQuestion5 = new Question("Positie in huishouden", options, null);
        _context.Questions.Add(defaultQuestion5);
        defaultQuestions.Add(defaultQuestion5);

        #endregion

        #region Leeftijd

        options = new List<Option>();
        options.Add(new Option("0-11", 1));
        options.Add(new Option("12-17", 2));
        options.Add(new Option("18-24", 3));
        options.Add(new Option("25-49", 4));
        options.Add(new Option("50-64", 5));
        options.Add(new Option("65+", 6));


        var defaultQuestion6 = new Question("Leeftijd", options, null);
        _context.Questions.Add(defaultQuestion6);
        defaultQuestions.Add(defaultQuestion6);

        #endregion

        defaultQuestions.Reverse();

        _context.SaveChanges();

        #endregion

        #region QuestionGroups

        var recruitmentQuestionGroup = new QuestionGroup
        {
            Questions = defaultQuestions,
            Codes = new List<Code>(),
            Name = "DefaultQuestions",
            isLotingGroup = false,
            isExtraQuestions = false,
            TenantId = tenantId
        };

        _context.QuestionGroups.Add(recruitmentQuestionGroup);

        #endregion

        #region Organizations

        var organization = new OrganizationClass("TestOrganization")
            { TenantId = tenantId, IsActive = true };
        var boss = _context.Users.SingleOrDefault(a => a.UserName == "Test@gmail.com");
        organization.ContactPersoon = boss ?? throw new InvalidOperationException();
        var organizationUser = new OrganizationUser(organization, boss) { TenantId = tenantId };
        organization.OrganizationUsers.Add(organizationUser);
        _context.Organizations.Add(organization);
        _context.SaveChanges();

        #endregion

        #region Phases

        #region Rekruting

        var rekrutingPhaseTask = new List<ToDoItems>
        {
            new ToDoItems("Kies een gemeente voor je Panel", true),
            new ToDoItems("Maak je eerste vaste Loting groepen aan", true),
            new ToDoItems("Start de 2de loting", true),
            new ToDoItems("Be eindig de 2de loting", true),
        };
        var rekrutingPhase = new Phase
        {
            PhaseType = PhaseType.Rekrutering,
            PhaseTasks = rekrutingPhaseTask,
        };

        _context.Phases.Add(rekrutingPhase);
        _context.SaveChanges();

        #endregion

        #region InformatieProject

        var informatePhaseTask = new List<ToDoItems>
        {
            new ToDoItems("Maak je project Pagina aan", true),
            new ToDoItems("Publish je project Pagina", true),
            new ToDoItems("Maak je eerste Posts", true),
            new ToDoItems("Maak je eerste verslagen", true),
        };
        var projectpaginaPhase = new Phase
        {
            PhaseType = PhaseType.InformatieProject,
            PhaseTasks = informatePhaseTask,
        };

        _context.Phases.Add(projectpaginaPhase);
        _context.SaveChanges();

        #endregion

        #region Faciliteren

        var faciliterenPhaseTask = new List<ToDoItems>
        {
            new ToDoItems("Plan je eerste bij eenkomst ", true),
            new ToDoItems("Hou je eerste voting", true),
            new ToDoItems("Publiceer de eerste resultaten van een voting", true),
        };
        var faciliterenPhase = new Phase
        {
            PhaseType = PhaseType.Faciliteren,
            PhaseTasks = faciliterenPhaseTask,
        };

        _context.Phases.Add(faciliterenPhase);
        _context.SaveChanges();

        #endregion

        #region Reflecteren

        var reflecterenPhaseTask = new List<ToDoItems>
        {
            new ToDoItems("Maak je enquete aan", true),
            new ToDoItems("Voeg je eerst enquete vragen toe", true),
            new ToDoItems("Stuur je enquete naar je Panel leden", true),
        };
        var reflecterenPhase = new Phase
        {
            PhaseType = PhaseType.Reflecteren,
            PhaseTasks = reflecterenPhaseTask,
        };

        _context.Phases.Add(reflecterenPhase);
        _context.SaveChanges();

        #endregion

        #endregion

        #region Panels

        var panel = new PanelClass("Mobiliteit", organization)
        {
            TenantId = tenantId
        };
        var panel2 = new PanelClass("Energie & Klimaat", organization)
        {
            TenantId = tenantId
        };
        _context.Panels.Add(panel);
        _context.Panels.Add(panel2);
        _context.SaveChanges();

        var panelPhase = new List<PanelPhase>
        {
            new PanelPhase(panel, rekrutingPhase, DateTime.UtcNow),
            new PanelPhase(panel, projectpaginaPhase),
            new PanelPhase(panel, faciliterenPhase),
            new PanelPhase(panel, reflecterenPhase),
        };

        var panelPhases2 = new List<PanelPhase>
        {
            new PanelPhase(panel2, rekrutingPhase, DateTime.UtcNow),
            new PanelPhase(panel2, projectpaginaPhase),
            new PanelPhase(panel2, faciliterenPhase),
            new PanelPhase(panel2, reflecterenPhase),
        };

        _context.PanelPhases.AddRange(panelPhase);
        _context.PanelPhases.AddRange(panelPhases2);

        _context.SaveChanges();

        foreach (var todoItem in rekrutingPhaseTask)
        {
            var panelphase = _context.PanelPhases.SingleOrDefault(p => p.Phase == rekrutingPhase && p.Panel == panel);
            var phasetoDoItem = new PhaseToDoItems
            {
                ToDoItems = todoItem,
                PanelPhase = panelphase ?? throw new InvalidOperationException(),
                IsFinished = false
            };
            _context.PhaseToDoItems.Add(phasetoDoItem);
            _context.SaveChanges();
        }

        #endregion

        #region Draw

        Draw draw = new Draw(true, 1);
        draw.Users.Add(_context.Users.First());

        #endregion

        #region Recruitments Test
        
        _context.Draws.Add(draw);
        _context.SaveChanges(); // Now draw.DrawId is valid

// 2. Create and save Recruitment FIRST
        Recruitment recruitment1 = new Recruitment()
        {
            Panel = panel,
            Gemeente = "Antwerpen",
            SizeOfRecruitment = 10
        };
        _context.Recruitments.Add(recruitment1);
        _context.SaveChanges(); // Generates recruitment1.RecruitmentId

// 3. Create QuestionGroups (linked to saved recruitment1)
        QuestionGroup questionGroup = new QuestionGroup()
        {
            Recruitment = recruitment1,
            Name = "Test Groep 1",
            isLotingGroup = true,
            isExtraQuestions = false,
            Percentage = 50
        };

        QuestionGroup questionGroup2 = new QuestionGroup()
        {
            Recruitment = recruitment1,
            Name = "Test Groep 2",
            isLotingGroup = true,
            isExtraQuestions = false,
            Percentage = 50
        };

        QuestionGroup extraQuestions = new QuestionGroup()
        {
            Recruitment = recruitment1,
            Name = "Extra Questions",
            isLotingGroup = false,
            isExtraQuestions = true,
            TenantId = tenantId
        };

// 4. Add QuestionGroups to context and save
        _context.QuestionGroups.Add(questionGroup);
        _context.QuestionGroups.Add(questionGroup2);
        _context.QuestionGroups.Add(extraQuestions);
        _context.SaveChanges(); // Now all QuestionGroups have valid IDs

// 5. Create UsedQuestions AFTER QuestionGroups are saved
        UsedQuestion used1 = new UsedQuestion()
        {
            Option = defaultQuestion1.Options.First(),
            Question = defaultQuestion1,
            QuestionGroup = questionGroup // Already saved
        };

        UsedQuestion used2 = new UsedQuestion()
        {
            Option = defaultQuestion2.Options.First(),
            Question = defaultQuestion2,
            QuestionGroup = questionGroup
        };

        UsedQuestion used3 = new UsedQuestion()
        {
            Option = defaultQuestion1.Options.First(),
            Question = defaultQuestion1,
            QuestionGroup = questionGroup2
        };

        UsedQuestion used4 = new UsedQuestion()
        {
            Option = defaultQuestion4.Options.First(),
            Question = defaultQuestion4,
            QuestionGroup = questionGroup2
        };

// 6. Link entities to recruitment1 AFTER ALL are saved
        recruitment1.ExtraQuestions = extraQuestions;
        recruitment1.DefaultQuestionsGroups.Add(questionGroup);
        recruitment1.DefaultQuestionsGroups.Add(questionGroup2);
        recruitment1.Draws.Add(draw); // Draw is already saved

// 7. Add UsedQuestions and final save
        _context.UsedQuestions.Add(used1);
        _context.UsedQuestions.Add(used2);
        _context.UsedQuestions.Add(used3);
        _context.UsedQuestions.Add(used4);
        _context.SaveChanges();

        #endregion

        #region Facilitations

        var facilitation =
            new Facilitation(organization, panel, DateTime.UtcNow.AddDays(12), 20, Facilitation.MeetingType.Fysiek)
                { TenantId = tenantId };
        _context.Facilitations.Add(facilitation);
        _context.SaveChanges();

        #endregion

        #region Documents

        var now = DateTime.UtcNow;

        var documents = new List<Document>
        {
            new(Guid.NewGuid(), "Advies Mobiliteit", panel, panel.PanelId, Visibility.Publiek,
                File.ReadAllBytes("wwwroot/dummy1.pdf"), now.AddDays(-30), ".pdf"),
            new(Guid.NewGuid(), "Klimaatplan Burgerideeën", panel, panel.PanelId, Visibility.PanelLeden,
                File.ReadAllBytes("wwwroot/dummy2.pdf"), now.AddDays(-20), ".pdf"),
            new(Guid.NewGuid(), "Advies Jeugdbeleid", panel, panel.PanelId, Visibility.Publiek,
                File.ReadAllBytes("wwwroot/dummy3.pdf"), now.AddDays(-15), ".pdf"),
            new(Guid.NewGuid(), "Voorstel Groene Ruimte", panel, panel.PanelId, Visibility.Prive,
                File.ReadAllBytes("wwwroot/dummy4.pdf"), now.AddDays(-10), ".pdf"),
            new(Guid.NewGuid(), "Burgerbevraging Mobiliteit", panel, panel.PanelId, Visibility.Publiek,
                File.ReadAllBytes("wwwroot/dummy5.pdf"), now.AddDays(-5), ".pdf")
        };

        _context.Documents.AddRange(documents);
        _context.SaveChanges();

        #endregion

        #region Enquete

        var enquete = new Enquete()
        {
            Published = false,
        };

        var question1 = new Question
        {
            Enquete = enquete,
            QuestionText = "Hoe vond u het verloop van de burgerpanel?",
        };
        var question2 = new Question
        {
            Enquete = enquete,
            QuestionText = "Hoe was de ervaring met bijeenkomsten online?",
        };
        var question3 = new Question
        {
            Enquete = enquete,
            QuestionText = "Hoe was de ervaring met bijeenkomsten in persoon?",
        };

        #region options

        question1.Options.Add(new Option("Zeer tevreden", 1));
        question1.Options.Add(new Option("tevreden", 2));
        question1.Options.Add(new Option("Neutraal", 3));
        question1.Options.Add(new Option("Ontevreden", 4));
        question1.Options.Add(new Option("Zeer Ontevreden", 5));

        question2.Options.Add(new Option("Zeer tevreden", 1));
        question2.Options.Add(new Option("tevreden", 2));
        question2.Options.Add(new Option("Neutraal", 3));
        question2.Options.Add(new Option("Ontevreden", 4));
        question2.Options.Add(new Option("Zeer Ontevreden", 5));

        question3.Options.Add(new Option("Zeer tevreden", 1));
        question3.Options.Add(new Option("tevreden", 2));
        question3.Options.Add(new Option("Neutraal", 3));
        question3.Options.Add(new Option("Ontevreden", 4));
        question3.Options.Add(new Option("Zeer Ontevreden", 5));

        #endregion

        enquete.Questions.Add(question1);
        enquete.Questions.Add(question2);
        enquete.Questions.Add(question3);

        _context.Enquetes.Add(enquete);
        panel.Enquete = enquete;
        _context.Panels.Update(panel);
        _context.SaveChanges();

        #endregion

        #region Aanbevelingen

        Recommendation recommendation = new Recommendation("Nieuw Jeugdbeleid",
            "Dit gaat over een aanpassing van het beleid binnen de organisatie", DateTime.Now.AddDays(5),
            new List<Vote>(), panel, panel.PanelId, "Publiek", false);
        _context.Recommendations.Add(recommendation);
        _context.SaveChanges();

        #endregion

        #region DefaultQuestionsForOrganizationWhenMakingPanel

        List<OrganizationQuestion> defaultQuestionsForOrganization = new List<OrganizationQuestion>();
        List<OrganizationOption> defaultOptionsForOrganization = new List<OrganizationOption>();

        var questionForOrganization =
            new OrganizationQuestion("Hoeveel tijd heb je nog voor de resultaten nodig zijn voor besluitvorming?");
        var optA = new OrganizationOption("Meer dan 6 maanden", 3);
        var optB = new OrganizationOption("Tussen 3 en 6 maanden", 2);
        var optC = new OrganizationOption("Minder dan 3 maanden", 1);
        var optD = new OrganizationOption("Minder dan 1 maand", 0);
        questionForOrganization.Options.AddRange(new[] { optA, optB, optC, optD });
        defaultQuestionsForOrganization.Add(questionForOrganization);
        defaultOptionsForOrganization.AddRange(new[] { optA, optB, optC, optD });

        questionForOrganization =
            new OrganizationQuestion(
                "Hoe belangrijk is het voor de opdrachtgever om representativiteit te garanderen?");
        optA = new OrganizationOption("Essentieel – een doorsnede van de bevolking", 3);
        optB = new OrganizationOption("Belangrijk, maar niet strikt nodig", 2);
        optC = new OrganizationOption("Nice-to-have, maar geen prioriteit", 1);
        optD = new OrganizationOption("Niet belangrijk", 0);
        questionForOrganization.Options.AddRange(new[] { optA, optB, optC, optD });
        defaultQuestionsForOrganization.Add(questionForOrganization);
        defaultOptionsForOrganization.AddRange(new[] { optA, optB, optC, optD });

        questionForOrganization = new OrganizationQuestion("Wat is het doel van het participatieproces?");
        optA = new OrganizationOption("Iedereen die wil mag input geven", 3);
        optB = new OrganizationOption("Vooral vaak ongehoorde stemmen bereiken", 2);
        optC = new OrganizationOption("Kwalitatieve input van een beperkte groep", 1);
        optD = new OrganizationOption("Een representatief oordeel van gewone burgers verkrijgen", 0);
        questionForOrganization.Options.AddRange(new[] { optA, optB, optC, optD });
        defaultQuestionsForOrganization.Add(questionForOrganization);
        defaultOptionsForOrganization.AddRange(new[] { optA, optB, optC, optD });

        questionForOrganization =
            new OrganizationQuestion(
                "Is er budget voorzien voor participatie met begeleiding, vergoedingen, organisatie, enz.?");
        optA = new OrganizationOption("Ja, ruim voldoende", 3);
        optB = new OrganizationOption("Ja, beperkt maar voldoende", 2);
        optC = new OrganizationOption("Nee, slechts symbolisch budget", 1);
        optD = new OrganizationOption("Nee, geen budget beschikbaar", 0);
        questionForOrganization.Options.AddRange(new[] { optA, optB, optC, optD });
        defaultQuestionsForOrganization.Add(questionForOrganization);
        defaultOptionsForOrganization.AddRange(new[] { optA, optB, optC, optD });

        questionForOrganization =
            new OrganizationQuestion("Hoe complex is het onderwerp waarvoor participatie wordt gezocht?");
        optA = new OrganizationOption("Erg complex en technisch", 3);
        optB = new OrganizationOption("Complex, maar met maatschappelijke impact", 2);
        optC = new OrganizationOption("Eerder eenvoudig, met heldere opties", 1);
        optD = new OrganizationOption("Erg eenvoudig en al breed gekend", 0);
        questionForOrganization.Options.AddRange(new[] { optA, optB, optC, optD });
        defaultQuestionsForOrganization.Add(questionForOrganization);
        defaultOptionsForOrganization.AddRange(new[] { optA, optB, optC, optD });

        questionForOrganization =
            new OrganizationQuestion("In welke mate is de politieke besluitvorming al in beweging of vastgelegd?");
        optA = new OrganizationOption("Er is nog volledige openheid", 3);
        optB = new OrganizationOption("Er zijn contouren, maar veel ligt nog open", 2);
        optC = new OrganizationOption("Er is een duidelijke richting", 1);
        optD = new OrganizationOption("De beslissing is in de praktijk al genomen", 0);
        questionForOrganization.Options.AddRange(new[] { optA, optB, optC, optD });
        defaultQuestionsForOrganization.Add(questionForOrganization);
        defaultOptionsForOrganization.AddRange(new[] { optA, optB, optC, optD });

        questionForOrganization =
            new OrganizationQuestion(
                "In welke mate is er bereidheid om de voorstellen van het panel ernstig te nemen?");
        optA = new OrganizationOption("Integraal over te nemen tenzij gemotiveerd", 3);
        optB = new OrganizationOption("In overweging nemen bij besluitvorming", 2);
        optC = new OrganizationOption("Dienen als inspiratie voor het beleid", 1);
        optD = new OrganizationOption("Symbolisch, zonder verplichting tot opvolging", 0);
        questionForOrganization.Options.AddRange(new[] { optA, optB, optC, optD });
        defaultQuestionsForOrganization.Add(questionForOrganization);
        defaultOptionsForOrganization.AddRange(new[] { optA, optB, optC, optD });

        questionForOrganization =
            new OrganizationQuestion("Hoe belangrijk is deliberatie (samen overleggen en afwegen) in dit proces?");
        optA = new OrganizationOption("Heel belangrijk – we willen goed doordachte voorstellen", 3);
        optB = new OrganizationOption("Belangrijk, maar niet essentieel", 2);
        optC = new OrganizationOption("Niet zo belangrijk – we willen vooral meningen verzamelen", 1);
        optD = new OrganizationOption("Onbelangrijk – we zoeken snelle input", 0);
        questionForOrganization.Options.AddRange(new[] { optA, optB, optC, optD });
        defaultQuestionsForOrganization.Add(questionForOrganization);
        defaultOptionsForOrganization.AddRange(new[] { optA, optB, optC, optD });

        questionForOrganization =
            new OrganizationQuestion(
                "Is er nood aan legitimiteit en vertrouwen bij het publiek voor dit beleidsthema?");
        optA = new OrganizationOption("Ja, vertrouwen is laag en moet versterkt worden", 3);
        optB = new OrganizationOption("Enigszins – het is een gevoelig thema", 2);
        optC = new OrganizationOption("Nee, er is al redelijk vertrouwen", 1);
        optD = new OrganizationOption("Geen idee of dit meespeelt", 0);
        questionForOrganization.Options.AddRange(new[] { optA, optB, optC, optD });
        defaultQuestionsForOrganization.Add(questionForOrganization);
        defaultOptionsForOrganization.AddRange(new[] { optA, optB, optC, optD });

        questionForOrganization =
            new OrganizationQuestion("Wat voor participatiemethode is al eerder toegepast op dit beleidsthema?");
        optA = new OrganizationOption("Nog niets – dit is een eerste stap", 3);
        optB = new OrganizationOption("Open inspraak of bevragingen", 2);
        optC = new OrganizationOption("Stakeholderoverleg of expertgroepen", 1);
        optD = new OrganizationOption("Allerlei vormen, inclusief al een burgerpanel", 0);
        questionForOrganization.Options.AddRange(new[] { optA, optB, optC, optD });
        defaultQuestionsForOrganization.Add(questionForOrganization);
        defaultOptionsForOrganization.AddRange(new[] { optA, optB, optC, optD });

        _context.OrganizationQuestions.AddRange(defaultQuestionsForOrganization);
        _context.OrganizationOptions.AddRange(defaultOptionsForOrganization);
        await _context.SaveChangesAsync();

        var defaultAnswerQuestions = defaultQuestionsForOrganization
            .Select(q => new OrganizationAnswerQuestion
            {
                Question = q,
                Option = null,
                Organization = organization
            })
            .ToList();

        _context.OrganizationAnswerQuestions.AddRange(defaultAnswerQuestions);
        await _context.SaveChangesAsync();

        #endregion


        _context.ChangeTracker.Clear();
    }
}