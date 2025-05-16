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
        organization.ContactPersoon = boss;
        var organizationUser = new OrganizationUser(organization, boss) { TenantId = tenantId };
        organization.OrganizationUsers.Add(organizationUser);
        _context.Organizations.Add(organization);
        _context.SaveChanges();

        #endregion

        #region Phases

        var phases = new List<Phase>();
        phases.Add(new Phase("Rekrutering", PhaseType.Rekrutering));
        _context.Phases.AddRange(phases);
        _context.SaveChanges();

        #endregion

        #region Panels

        var panel = new PanelClass("Mobiliteit", organization, phases)
        {
            TenantId = tenantId
        };
        var panel2 = new PanelClass("Energie & Klimaat", organization, phases)
        {
            TenantId = tenantId
        };
        var panel3 = new PanelClass("Woonbeleid", organization, phases)
        {
            TenantId = tenantId
        };

        var panel4 = new PanelClass("Test", organization, phases)
        {
            TenantId = tenantId
        };
        _context.Panels.Add(panel4);
        _context.Panels.Add(panel2);
        _context.Panels.Add(panel);
        _context.Panels.Add(panel3);
        _context.SaveChanges();

        #endregion

        #region Draw

        Draw draw = new Draw(true, 1);
        draw.Users.Add(_context.Users.FirstOrDefault());

        #endregion

        #region Recruitments Test
        Recruitment recruitment1 = new Recruitment()
        {
            Panel = panel,
            Gemeente = "Antwerpen",
            SizeOfRecruitment = 10
        };
        #region QuestionGroup+usedQuestions

        QuestionGroup questionGroup = new QuestionGroup()
        {
            Recruitment = recruitment1,
            Name = "Test Groep 1",
            isLotingGroup = true,
            isExtraQuestions = false,
            Percentage = 50
        };
        UsedQuestion used1 = new UsedQuestion()
        {
            Option = defaultQuestion1.Options.FirstOrDefault(),
            Question = defaultQuestion1,
            QuestionGroup = questionGroup

        };
        UsedQuestion used2 = new UsedQuestion()
        {
            Option = defaultQuestion2.Options.FirstOrDefault(),
            Question = defaultQuestion2,
            QuestionGroup = questionGroup

        };
        
        QuestionGroup questionGroup2 = new QuestionGroup()
        {
            Recruitment = recruitment1,
            Name = "Test Groep 2",
            isLotingGroup = true,
            isExtraQuestions = false,
            Percentage = 50
        };
        var ExtraQuestions = new QuestionGroup()
        {
            RecruitmentId = recruitment1.RecruitmentId,
            Name = "Extra Questions",
            isLotingGroup = false,
            isExtraQuestions = true,
            TenantId = tenantId
        };
        recruitment1.ExtraQuestions = ExtraQuestions;
        UsedQuestion used3 = new UsedQuestion()
        {
            Option = defaultQuestion1.Options.FirstOrDefault(),
            Question = defaultQuestion1,
            QuestionGroup = questionGroup2

        };
        UsedQuestion used4 = new UsedQuestion()
        {
            Option = defaultQuestion4.Options.FirstOrDefault(),
            Question = defaultQuestion4,
            QuestionGroup = questionGroup2

        };
        #endregion

        
        recruitment1.DefaultQuestionsGroups.Add(questionGroup);
        recruitment1.DefaultQuestionsGroups.Add(questionGroup2);
        recruitment1.Draws.Add(draw);
        _context.Recruitments.Add(recruitment1);
        _context.QuestionGroups.Add(questionGroup);
        _context.QuestionGroups.Add(questionGroup2);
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
            new(Guid.NewGuid(), "Klimaatplan Burgerideeën", panel2, panel2.PanelId, Visibility.PanelLeden,
                File.ReadAllBytes("wwwroot/dummy2.pdf"), now.AddDays(-20), ".pdf"),
            new(Guid.NewGuid(), "Advies Jeugdbeleid", panel3, panel3.PanelId, Visibility.Publiek,
                File.ReadAllBytes("wwwroot/dummy3.pdf"), now.AddDays(-15), ".pdf"),
            new(Guid.NewGuid(), "Voorstel Groene Ruimte", panel, panel.PanelId, Visibility.Prive,
                File.ReadAllBytes("wwwroot/dummy4.pdf"), now.AddDays(-10), ".pdf"),
            new(Guid.NewGuid(), "Burgerbevraging Mobiliteit", panel2, panel2.PanelId, Visibility.Publiek,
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
        question1.Options.Add(new Option("Zeer tevreden",1));
        question1.Options.Add(new Option("tevreden",2));
        question1.Options.Add(new Option("Neutraal",3));
        question1.Options.Add(new Option("Ontevreden",4));
        question1.Options.Add(new Option("Zeer Ontevreden",5));
        
        question2.Options.Add(new Option("Zeer tevreden",1));
        question2.Options.Add(new Option("tevreden",2));
        question2.Options.Add(new Option("Neutraal",3));
        question2.Options.Add(new Option("Ontevreden",4));
        question2.Options.Add(new Option("Zeer Ontevreden",5));
        
        question3.Options.Add(new Option("Zeer tevreden",1));
        question3.Options.Add(new Option("tevreden",2));
        question3.Options.Add(new Option("Neutraal",3));
        question3.Options.Add(new Option("Ontevreden",4));
        question3.Options.Add(new Option("Zeer Ontevreden",5));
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
        
        Recommendation recommendation = new Recommendation("Nieuw Jeugdbeleid", "Dit gaat over een aanpassing van het beleid binnen de organisatie",DateTime.Now.AddDays(5),new List<Vote>(), panel, panel.PanelId,"Publiek",false);
        _context.Recommendations.Add(recommendation);
        _context.SaveChanges();
        #endregion
        
        _context.ChangeTracker.Clear();
    }
}