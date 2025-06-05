using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace BurgerPanelDAL.Seeders;

public class DataSeeder(BurgerPanelDbContext context,UserManager<UserClass> userManager)
{
    public async Task Seed(IConfiguration config)
    {
        var tenantId = config["AvailableTenants:Tenants:0:Id"] ??
                       throw new ArgumentNullException(nameof(config), "tenant is null");

        await context.Tenants.AddAsync(new Tenant(tenantId, tenantId));

        #region DefaultQuestions

        var defaultQuestions = new List<Question>();

        #region Geslacht

        var options = new List<Option>();
        options.Add(new Option("Man", 1));
        options.Add(new Option("Vrouw", 2));
        var defaultQuestion1 = new Question("Geslacht", options, null);
        context.Questions.Add(defaultQuestion1);
        defaultQuestions.Add(defaultQuestion1);

        #endregion

        #region Huidige nationaliteit

        options = new List<Option>();
        options.Add(new Option("Belgische", 1));
        options.Add(new Option("niet-belgische(EU nationaliteit)", 2));
        options.Add(new Option("niet-belgische(niet EU nationaliteit)", 3));

        var defaultQuestion2 = new Question("Huidige nationaliteit", options, null);
        context.Questions.Add(defaultQuestion2);
        defaultQuestions.Add(defaultQuestion2);

        #endregion

        #region Geboorte nationaliteit

        options = new List<Option>();
        options.Add(new Option("Belgische", 1));
        options.Add(new Option("niet-belgische(EU nationaliteit)", 2));
        options.Add(new Option("niet-belgische(niet EU nationaliteit)", 3));
        var defaultQuestion3 = new Question("Geboorte nationaliteit", options, null);
        context.Questions.Add(defaultQuestion3);
        defaultQuestions.Add(defaultQuestion3);

        #endregion

        #region Herkomst

        options = new List<Option>();
        options.Add(new Option("Belgische", 1));
        options.Add(new Option("niet-belgische(EU nationaliteit)", 2));
        options.Add(new Option("niet-belgische(niet EU nationaliteit)", 3));

        var defaultQuestion4 = new Question("Herkomst", options, null);
        context.Questions.Add(defaultQuestion4);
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
        context.Questions.Add(defaultQuestion5);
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
        context.Questions.Add(defaultQuestion6);
        defaultQuestions.Add(defaultQuestion6);

        #endregion

        defaultQuestions.Reverse();

        context.SaveChanges();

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

        context.QuestionGroups.Add(recruitmentQuestionGroup);

        #endregion

        #region Organizations

        var organization = new OrganizationClass("TestOrganization")
            { TenantId = tenantId, IsActive = true };
        var boss = context.Users.SingleOrDefault(a => a.UserName == "Test@gmail.com");
        organization.ContactPersoon = boss ?? throw new InvalidOperationException();
        var organizationUser = new OrganizationUser(organization, boss) { TenantId = tenantId };
        organization.OrganizationUsers.Add(organizationUser);
        context.Organizations.Add(organization);
        context.SaveChanges();

        #endregion

        #region Phases

        #region Rekruting

        var rekrutingPhaseTask = new List<ToDoItems>
        {
            new("Kies een gemeente voor je Panel", true),
            new("Maak je eerste vaste Loting groepen aan", true),
            new("Start de 2de loting", true),
            new("Be eindig de 2de loting", true)
        };
        var rekrutingPhase = new Phase
        {
            PhaseType = PhaseType.Rekrutering,
            PhaseTasks = rekrutingPhaseTask
        };

        context.Phases.Add(rekrutingPhase);
        context.SaveChanges();

        #endregion

        #region InformatieProject

        var informatePhaseTask = new List<ToDoItems>
        {
            new("Maak je eerste Posts", true),
            new("Maak je eerste verslag", true),
            new("Voeg je eerste time line post toe", true)
        };
        var projectpaginaPhase = new Phase
        {
            PhaseType = PhaseType.InformatieProject,
            PhaseTasks = informatePhaseTask
        };

        context.Phases.Add(projectpaginaPhase);
        context.SaveChanges();

        #endregion

        #region Faciliteren

        var faciliterenPhaseTask = new List<ToDoItems>
        {
            new("Plan je eerste bij eenkomst", true),
            new("Hou je eerste voting", true),
            new("Publiceer de eerste resultaten van een voting", true)
        };
        var faciliterenPhase = new Phase
        {
            PhaseType = PhaseType.Faciliteren,
            PhaseTasks = faciliterenPhaseTask
        };

        context.Phases.Add(faciliterenPhase);
        context.SaveChanges();

        #endregion

        #region Reflecteren

        var reflecterenPhaseTask = new List<ToDoItems>
        {
            new("Maak je enquete aan", true),
            new("Voeg je eerst enquete vragen toe", true),
            new("Stuur je enquete naar je Panel leden", true)
        };
        var reflecterenPhase = new Phase
        {
            PhaseType = PhaseType.Reflecteren,
            PhaseTasks = reflecterenPhaseTask
        };

        context.Phases.Add(reflecterenPhase);
        context.SaveChanges();

        #endregion

        #endregion

        #region Panels

        var panel = new PanelClass("Mobiliteit", organization)
        {
            TenantId = tenantId,
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)),
            Objective = "Heel feel Geld maken door mijn eigen paneleden in een crypto scam te brengen"
        };
        context.Panels.Add(panel);
        context.SaveChanges();

        var panelPhase = new List<PanelPhase>
        {
            new(panel, rekrutingPhase, DateTime.UtcNow),
            new(panel, projectpaginaPhase),
            new(panel, faciliterenPhase),
            new(panel, reflecterenPhase)
        };

        context.PanelPhases.AddRange(panelPhase);

        context.SaveChanges();

        foreach (var todoItem in rekrutingPhaseTask)
        {
            var panelphase = context.PanelPhases.SingleOrDefault(p => p.Phase == rekrutingPhase && p.Panel == panel);
            var phasetoDoItem = new PhaseToDoItems
            {
                ToDoItems = todoItem,
                PanelPhase = panelphase ?? throw new InvalidOperationException(),
                IsFinished = false
            };
            context.PhaseToDoItems.Add(phasetoDoItem);
            context.SaveChanges();
        }

        var announcement = new Announcement("Welkom", "Bij de beste panel ooit bitches",
            DateOnly.FromDateTime(DateTime.UtcNow), panel);
        context.Announcements.Add(announcement);
        context.SaveChanges();

        #endregion

        #region Recruitments Test

        var recruitment1 = new Recruitment
        {
            Panel = panel,
            Gemeente = "Antwerpen",
            SizeOfRecruitment = 1
        };

        #region QuestionGroup+usedQuestions

        var questionGroup = new QuestionGroup
        {
            Recruitment = recruitment1,
            Name = "Test Groep 1",
            isLotingGroup = true,
            isExtraQuestions = false,
            Percentage = 100
        };

        var extraQuestions = new QuestionGroup
        {
            Recruitment = recruitment1,
            Name = "Extra Questions",
            isLotingGroup = false,
            isExtraQuestions = true,
            TenantId = tenantId
        };

// 4. Add QuestionGroups to context and save
        context.QuestionGroups.Add(questionGroup);
        context.QuestionGroups.Add(extraQuestions);
        context.SaveChanges(); // Now all QuestionGroups have valid IDs

// 5. Create UsedQuestions AFTER QuestionGroups are saved
        var used1 = new UsedQuestion
        {
            Option = defaultQuestion1.Options.First(),
            Question = defaultQuestion1,
            QuestionGroup = questionGroup // Already saved
        };

        var used2 = new UsedQuestion
        {
            Option = defaultQuestion2.Options.First(),
            Question = defaultQuestion2,
            QuestionGroup = questionGroup
        };


// 6. Link entities to recruitment1 AFTER ALL are saved
        recruitment1.ExtraQuestions = extraQuestions;
        recruitment1.DefaultQuestionsGroups.Add(questionGroup);

// 7. Add UsedQuestions and final save
        context.UsedQuestions.Add(used1);
        context.UsedQuestions.Add(used2);
        context.SaveChanges();

        #endregion

        #endregion

        #region Facilitations

        var facilitation =
            new Facilitation(organization, panel, DateTime.UtcNow.AddDays(12), 20, Facilitation.MeetingType.Fysiek)
                { TenantId = tenantId };
        context.Facilitations.Add(facilitation);
        context.SaveChanges();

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

        context.Documents.AddRange(documents);
        context.SaveChanges();

        #endregion

        #region Enquete

        var enquete = new Enquete
        {
            Published = false
        };

        var question1 = new Question
        {
            Enquete = enquete,
            QuestionText = "Hoe vond u het verloop van de burgerpanel?"
        };
        var question2 = new Question
        {
            Enquete = enquete,
            QuestionText = "Hoe was de ervaring met bijeenkomsten online?"
        };
        var question3 = new Question
        {
            Enquete = enquete,
            QuestionText = "Hoe was de ervaring met bijeenkomsten in persoon?"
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

        context.Enquetes.Add(enquete);
        panel.Enquete = enquete;
        context.Panels.Update(panel);
        context.SaveChanges();

        #endregion

        #region Aanbevelingen

        var recommendation = new Recommendation("Nieuw Jeugdbeleid",
            "Dit gaat over een aanpassing van het beleid binnen de organisatie", DateTime.UtcNow.AddDays(5),
            new List<Vote>(), panel, panel.PanelId, "Publiek", false);
        context.Recommendations.Add(recommendation);
        context.SaveChanges();

        #endregion

        #region DefaultQuestionsForOrganizationWhenMakingPanel

        var defaultQuestionsForOrganization = new List<OrganizationQuestion>();
        var defaultOptionsForOrganization = new List<OrganizationOption>();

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

        context.OrganizationQuestions.AddRange(defaultQuestionsForOrganization);
        context.OrganizationOptions.AddRange(defaultOptionsForOrganization);
        await context.SaveChangesAsync();

        var defaultAnswerQuestions = defaultQuestionsForOrganization
            .Select(q => new OrganizationAnswerQuestion
            {
                Question = q,
                Option = null,
                Organization = organization
            })
            .ToList();

        context.OrganizationAnswerQuestions.AddRange(defaultAnswerQuestions);
        await context.SaveChangesAsync();

        #endregion

         #region Tenant and User Setup
var organisationName = "Gemeente Mortsel";

var gemeenteMortselTenant = context.Tenants.SingleOrDefault(t => t.Name == organisationName);
var mortselUser1 = context.Users.SingleOrDefault(u => u.UserName == "j.vandermeer@mortsel.be");
var mortselUser2 = context.Users.SingleOrDefault(u => u.UserName == "j.vandermer@mortsel.be");
#endregion

        #region Organization Setup
// Organisatie voor eerste gebruiker
var organisation1 = new OrganizationClass(organisationName)
{ 
    TenantId = gemeenteMortselTenant.Id, 
    IsActive = true 
};
organisation1.ContactPersoon = mortselUser1;
var organizationUser1 = new OrganizationUser(organisation1, mortselUser1) 
{ 
    TenantId = gemeenteMortselTenant.Id 
};
organisation1.OrganizationUsers.Add(organizationUser1);
context.Organizations.Add(organisation1);

// Organisatie voor tweede gebruiker
var organisation2 = new OrganizationClass(organisationName)
{ 
    TenantId = gemeenteMortselTenant.Id, 
    IsActive = true 
};
organisation2.ContactPersoon = mortselUser2;
var organizationUser2 = new OrganizationUser(organisation2, mortselUser2) 
{ 
    TenantId = gemeenteMortselTenant.Id 
};
organisation2.OrganizationUsers.Add(organizationUser2);
context.Organizations.Add(organisation2);

await context.SaveChangesAsync();
#endregion

        #region Panel Setup
var panelLlLClass = new PanelClass()
{
    TenantId = gemeenteMortselTenant.Id,
    Organization = organisation2,
    StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
    EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(6)),
    Topic = "Mobiliteit in Mortsel",
    Phases = new List<PanelPhase>(),
    Objective = "Verbetering van de mobiliteit in Mortsel"
};
#endregion

        #region Recruitment Setup
var recruitment = new Recruitment
{
    Panel = panelLlLClass,
    Gemeente = "Mortsel",
    SizeOfRecruitment = 1000,
};
#endregion

        #region Question Groups Setup
        var questionGroup1 = new QuestionGroup
        {
            Name = "Demografische vragen",
            isLotingGroup = true,
            isExtraQuestions = false,
            Percentage = 60,
            TenantId = gemeenteMortselTenant.Id,
            Recruitment = recruitment
        };

// (A) 124 GEBRUIKTE CODES (72 meedoen, 52 niet)
        for (int i = 0; i < 124; i++)
        {
            var code = new Code(questionGroup1, GenerateUniqueCode())
            {
                SignedUp = true,
                Participating = (i < 72)  // Eerste 72 doen mee
            };
            questionGroup1.Codes.Add(code);

            if (code.Participating)
            {
                await userManager.CreateAsync(
                    new UserClass
                    {
                        Email = $"user{Guid.NewGuid().ToString("N").Substring(0, 6)}@example.com",
                        UserName = $"user{Guid.NewGuid().ToString("N").Substring(0, 6)}",
                        BirthDate = RandomBirthDate(),
                        PersonalCode = code.Value,
                        Role = Role.Burger,
                        EmailConfirmed = true
                    },
                    $"{code.Value}At&"
                );
            }
        }

// (B) 476 NIET-GEBRUIKTE CODES (SignedUp = false)
        for (int i = 0; i < 476; i++)
        {
            questionGroup1.Codes.Add(new Code(questionGroup1, GenerateUniqueCode())
            {
                SignedUp = false,  // Nog niet gebruikt
                Participating = false
            });
        }

        var questionGroup2 = new QuestionGroup
        {
            Name = "Mobiliteitsvragen",
            isLotingGroup = true,
            isExtraQuestions = false,
            Percentage = 40,
            TenantId = gemeenteMortselTenant.Id,
            Recruitment = recruitment
        };

// (A) 84 GEBRUIKTE CODES (39 meedoen, 45 niet)
        for (int i = 0; i < 84; i++)
        {
            var code = new Code(questionGroup2, GenerateUniqueCode())
            {
                SignedUp = true,
                Participating = (i < 40)  // Eerste 40 doen mee
            };
            questionGroup2.Codes.Add(code);

            if (code.Participating)
            {
                await userManager.CreateAsync(
                    new UserClass
                    {
                        Email = $"user{Guid.NewGuid().ToString("N").Substring(0, 6)}@example.com",
                        UserName = $"user{Guid.NewGuid().ToString("N").Substring(0, 6)}",
                        BirthDate = RandomBirthDate(),
                        PersonalCode = code.Value,
                        Role = Role.Burger,
                        EmailConfirmed = true
                    },
                    $"{code.Value}At&"
                );
            }
        }

// (B) 316 NIET-GEBRUIKTE CODES (SignedUp = false)
        for (int i = 0; i < 316; i++)
        {
            questionGroup2.Codes.Add(new Code(questionGroup2, GenerateUniqueCode())
            {
                SignedUp = false,  // Nog niet gebruikt
                Participating = false
            });
        }
string GenerateUniqueCode()
{
    return Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
}
DateOnly RandomBirthDate()
{
    var random = new Random();
    int age = random.Next(18, 80);
    int year = DateTime.UtcNow.Year - age;
    int month = random.Next(1, 13);
    int day = random.Next(1, DateTime.DaysInMonth(year, month) + 1);
    return new DateOnly(year, month, day);
}
var extraQuestion = new Question("Hoe vaak gebruikt u het openbaar vervoer?", new List<Option>(), null);
extraQuestion.Options.Add(new Option("Dagelijks", 1));
extraQuestion.Options.Add(new Option("Enkele keren per week", 2));
extraQuestion.Options.Add(new Option("Enkele keren per maand", 3));
extraQuestion.Options.Add(new Option("Zelden of nooit", 4));

var extraQuestionGroup = new QuestionGroup
{
    Name = "Extra vragen",
    isLotingGroup = false,
    isExtraQuestions = true,
    Questions = new List<Question>(),
    TenantId = gemeenteMortselTenant.Id,
    Recruitment = recruitment
};

extraQuestionGroup.Questions.Add(extraQuestion);

context.QuestionGroups.Add(questionGroup1);
context.QuestionGroups.Add(questionGroup2);
context.QuestionGroups.Add(extraQuestionGroup);
#endregion

        #region Used Questions Setup
var useda = new UsedQuestion
{
    Option = defaultQuestion1.Options.First(),
    Question = defaultQuestion1,
    QuestionGroup = questionGroup2 
};

var usedb = new UsedQuestion
{
    Option = defaultQuestion2.Options.First(),
    Question = defaultQuestion2,
    QuestionGroup = questionGroup1
};

context.UsedQuestions.Add(useda);
context.UsedQuestions.Add(usedb);
#endregion

        #region Finalize Recruitment
recruitment.ExtraQuestions = extraQuestions;
context.Recruitments.Add(recruitment);
context.Questions.Add(extraQuestion);
#endregion

        #region Create Codes


        #endregion

        #region Panel Phases Setup
var panelPhase22 = new List<PanelPhase>
{
    new(panelLlLClass, rekrutingPhase, DateTime.UtcNow),
    new(panelLlLClass, projectpaginaPhase),
    new(panelLlLClass, faciliterenPhase),
    new(panelLlLClass, reflecterenPhase)
};
panelLlLClass.Phases = panelPhase22;
var currentPhase = panelLlLClass.GetCurrentPhase();

context.Panels.Add(panelLlLClass);
await context.SaveChangesAsync();
#endregion

        #region ToDo Items Setup
foreach (var todoItem in currentPhase.Phase.PhaseTasks)
    context.PhaseToDoItems.Add(new PhaseToDoItems
    {
        ToDoItems = todoItem,
        PanelPhase = currentPhase,
        IsFinished = false
    });

await context.SaveChangesAsync();
#endregion


        for (int i = 0; i < 101; i++)
        {
            var newUser = new UserClass
            {
                Email = $"participant{Guid.NewGuid().ToString("N").Substring(0, 6)}@example.com",
                UserName = $"participant{Guid.NewGuid().ToString("N").Substring(0, 8)}",
                BirthDate = RandomBirthDate(),
                Role = Role.PanelLid,
                EmailConfirmed = true
            };

            var password = $"Participant{i}At&";

            var createResult = await userManager.CreateAsync(newUser, password);

            if (createResult.Succeeded)
            {
                var participant = new PanelParticipant(false, newUser, panelLlLClass);
                context.PanelParticipants.Add(participant);
            }
            else
            {
                Console.WriteLine(
                    $"Failed to create user: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
            }
        }

        var recommendation2 = new Recommendation(
            title: "Verbetering fietsinfrastructuur in Mortsel",
            description:
            "Dit voorstel beoogt de aanleg van veilige fietspaden en fietsenstallingen in het centrum van Mortsel, " +
            "met speciale aandacht voor schoolroutes en verbindingen naar openbaar vervoer.",
            dueDate: DateTime.UtcNow.AddDays(30),
            votes: new List<Vote>(),
            panel: panelLlLClass,
            panelId: panel.PanelId,
            visibility: "Publiek",
            isFinished: false
        );

        context.Recommendations.Add(recommendation2);
        await context.SaveChangesAsync();

        // Lijst van realistische commentaren
        var realisticComments = new List<string?>
        {
            "Eindelijk! Fietsen in Mortsel is nu echt gevaarlijk.",
            "Goed plan, maar wat met de parkeerplaatsen voor auto's?",
            "Als dit betekent dat er minder auto's rijden, ben ik volledig voor!",
            "Niet akkoord - dit gaat ten koste van de winkels in het centrum.",
            "Prima idee, maar zorg voor voldoende verlichting 's nachts.",
            "Waarom niet eerst de bestaande fietspaden onderhouden?",
            "Als ouder van schoolgaande kinderen steun ik dit volledig.",
            "Te duur voor wat het oplevert. Er zijn belangrijkere zaken.",
            "Akkoord, maar alleen als er ook voldoende fietsenstallingen komen.",
            "Dit past perfect in het klimaatbeleid van de gemeente.",
            "Ik onthoud me - er is niet genoeg overleg geweest met bewoners.",
            "Fantastisch initiatief! Mortsel wordt zo veel leefbaarder.",
            "Niet nodig - er zijn al voldoende fietspaden.",
            "Alleen doen als er ook handhaving komt op foutparkeren.",
            ""
        };

        // Creëer stemmen voor alle paneldeelnemers
        var random = new Random();
        var panelParticipants = context.PanelParticipants.ToList();
        foreach (var participant in panelParticipants)
        {
            // Willekeurig stemtype kiezen
            var voteType = (VoteType)random.Next(0, 3);

            // Willekeurig commentaar kiezen (30% kans op geen commentaar)
            string? comment = random.Next(0, 10) < 3 ? null : realisticComments[random.Next(realisticComments.Count)];

            var vote = new Vote(
                voted: voteType,
                recommendationId: recommendation2.RecommendationId,
                userId: Guid.Parse(participant.User.Id),
                comment: comment
            );

            context.Votes.Add(vote);
            recommendation2.Votes.Add(vote);
        }
        #region Enquete with 4 General Questions

        var generalEnquete = new Enquete
        {
            Published = false,
           StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30))
        };

        var generalQuestions = new List<Question>
        {
            new()
            {
                Enquete = generalEnquete,
                QuestionText = "Hoe tevreden bent u over het verloop van het burgerpanel?",
                Options = new List<Option>
                {
                    new("Zeer tevreden", 1),
                    new("Tevreden", 2),
                    new("Neutraal", 3),
                    new("Ontevreden", 4),
                    new("Zeer ontevreden", 5)
                }
            },
            new()
            {
                Enquete = generalEnquete,
                QuestionText = "Hoe duidelijk vond u de informatie die werd verstrekt?",
                Options = new List<Option>
                {
                    new("Zeer duidelijk", 1),
                    new("Duidelijk", 2),
                    new("Neutraal", 3),
                    new("Onvoldoende duidelijk", 4),
                    new("Helemaal niet duidelijk", 5)
                }
            },
            new()
            {
                Enquete = generalEnquete,
                QuestionText = "In hoeverre voelde u zich betrokken bij het proces?",
                Options = new List<Option>
                {
                    new("Zeer betrokken", 1),
                    new("Redelijk betrokken", 2),
                    new("Neutraal", 3),
                    new("Weinig betrokken", 4),
                    new("Helemaal niet betrokken", 5)
                }
            },
            new()
            {
                Enquete = generalEnquete,
                QuestionText = "Zou u in de toekomst opnieuw willen deelnemen aan een burgerpanel?",
                Options = new List<Option>
                {
                    new("Zeker wel", 1),
                    new("Waarschijnlijk wel", 2),
                    new("Weet niet", 3),
                    new("Waarschijnlijk niet", 4),
                    new("Zeker niet", 5)
                }
            }
        };

        context.Enquetes.Add(generalEnquete);
        context.Questions.AddRange(generalQuestions);

        panelLlLClass.Enquete = generalEnquete;
        
        context.Panels.Update(panelLlLClass);

        
        foreach (var participant in panelParticipants)
        {
            foreach (var question in enquete.Questions)
            {
                // Selecteer een willekeurige optie
                var randomOptionIndex = random.Next(question.Options.Count);
                var selectedOption = question.Options.ToList()[randomOptionIndex];

                // Maak een nieuw UsedQuestion antwoord aan
                var answer = new UsedQuestion
                {
                    Question = question,
                    Option = selectedOption,
                    User = participant.User,
                };

                context.UsedQuestions.Add(answer);
            }
        }

// 4. Sla alle antwoorden op
        await context.SaveChangesAsync();

        #endregion
        await context.SaveChangesAsync();

        context.ChangeTracker.Clear();

        
        context.ChangeTracker.Clear();
    }
}