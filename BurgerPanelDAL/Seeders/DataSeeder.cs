using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelDAL.Seeders;

public class DataSeeder
{
    private readonly BurgerPanelDbContext _context;

    public DataSeeder(BurgerPanelDbContext context)
    {
        _context = context;
    }


    //TODO implement criteria
    public void Seed()
    {
        #region DefaultQuestions
        List<Question> defaultQuestions = new List<Question>();
        
        #region Geslacht

        var options = new List<Option>();
        options.Add(new Option("Man"));
        options.Add(new Option("Vrouw"));
        var defaultQuestion1 = new Question("Geslacht", options, null);
        _context.Questions.Add(defaultQuestion1);
        defaultQuestions.Add(defaultQuestion1);

        #endregion
        #region Huidige nationaliteit

        options = new List<Option>();
        options.Add(new Option("Belgische"));
        options.Add(new Option("niet-belgische(EU nationaliteit)"));
        options.Add(new Option("niet-belgische(niet EU nationaliteit)"));

        var defaultQuestion2 = new Question("Huidige nationaliteit", options, null);
        _context.Questions.Add(defaultQuestion2);
        defaultQuestions.Add(defaultQuestion2);
        
        #endregion
        #region Geboorte nationaliteit
        
        options = new List<Option>();
        options.Add(new Option("Belgische"));
        options.Add(new Option("niet-belgische(EU nationaliteit)"));
        options.Add(new Option("niet-belgische(niet EU nationaliteit)"));
        var defaultQuestion3 = new Question("Geboorte nationaliteit", options, null);
        _context.Questions.Add(defaultQuestion3);
        defaultQuestions.Add(defaultQuestion3);
        
        #endregion
        #region Herkomst
        
        options = new List<Option>();
        options.Add(new Option("Belgische"));
        options.Add(new Option("niet-belgische(EU nationaliteit)"));
        options.Add(new Option("niet-belgische(niet EU nationaliteit)"));
        
        var defaultQuestion4 = new Question("Herkomst", options, null);
        _context.Questions.Add(defaultQuestion4);
        defaultQuestions.Add(defaultQuestion4);
        
        #endregion
        #region Positie in huishouden
        
        options = new List<Option>();
        options.Add(new Option("alleenwoned"));
        options.Add(new Option("aleenstaande ouder kind bij alleenstaande"));
        options.Add(new Option("ouder gehuwd zonder kinderen"));
        options.Add(new Option("kind bij gehuwd paar"));
        options.Add(new Option("ongehuwd samenwonend met kind(eren)"));
        options.Add(new Option("ongehuwd samenwonend zonder kind(eren)"));
        options.Add(new Option("kind bij ongehuwd samenwonend paar"));
        options.Add(new Option("inwonende andere persoon andere persoon"));

        var defaultQuestion5 = new Question("Positie in huishouden", options, null);
        _context.Questions.Add(defaultQuestion5);
        defaultQuestions.Add(defaultQuestion5);
        
        #endregion
        #region Leeftijd
        
        options = new List<Option>();
        options.Add(new Option("0-11"));
        options.Add(new Option("12-17"));
        options.Add(new Option("18-24"));
        options.Add(new Option("25-49"));
        options.Add(new Option("50-64"));
        options.Add(new Option("65+"));


        var defaultQuestion6 = new Question("Leeftijd", options, null);
        _context.Questions.Add(defaultQuestion6);
        defaultQuestions.Add(defaultQuestion6);
        
        #endregion

        defaultQuestions.Reverse();
        
        _context.SaveChanges();
        #endregion

        #region QuestionGroups

        var recruitmentQuestionGroup = new List<QuestionGroup>();
        recruitmentQuestionGroup.Add(new QuestionGroup
        {
            Questions = defaultQuestions,
            Codes = new (),
            isLotingGroup = false,
            isExtraQuestions = false
        });
        
        #endregion

        #region Organizations

        OrganizationClass organization = new OrganizationClass("TestOrganization");
        var boss = new UserClass
        {
            UserName = "BigBoss",
            Email = "BigBoss@gmail.com",
            PersonalCode = "BigBoss",
            EmailConfirmed = true,
        };

        _context.Users.Add(boss);
        organization.ContactPersoon = boss;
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
        
        var panel = new PanelClass("Mobiliteit", organization, phases);
        var panel2 = new PanelClass("Energie & Klimaat", organization, phases);
        var panel3 = new PanelClass("Woonbeleid", organization, phases);

        PanelClass panelss = new PanelClass("Test", organization, phases);
        _context.Panels.Add(panelss);
        _context.SaveChanges();

        
        #endregion

        #region Draw
        
        Draw draw = new Draw(true, 1);
        draw.Users.Add(_context.Users.FirstOrDefault());

        #endregion

        #region Recruitments
        Recruitment recruitment1 = new Recruitment(panel, recruitmentQuestionGroup);
        recruitment1.Draws.Add(draw);
        _context.Recruitments.Add(recruitment1);
        _context.SaveChanges();
        
        #endregion

        #region Facilitations
        Facilitation facilitation = new Facilitation(organization, panel, DateTime.Now.AddDays(12), 20, Facilitation.MeetingType.Fysiek);
        _context.Facilitations.Add(facilitation);
        _context.SaveChanges();
        #endregion
        
        #region Documents

        var now = DateTime.Now;

        var documents = new List<Document>
        {
            new (Guid.NewGuid(), "Advies Mobiliteit", panel, panel.PanelId, Visibility.Publiek, File.ReadAllBytes("wwwroot/dummy1.pdf"), now.AddDays(-30)),
            new (Guid.NewGuid(), "Klimaatplan Burgerideeën", panel, panel.PanelId, Visibility.PanelLeden, File.ReadAllBytes("wwwroot/dummy2.pdf"), now.AddDays(-20)),
            new (Guid.NewGuid(), "Advies Jeugdbeleid", panel, panel.PanelId, Visibility.Publiek, File.ReadAllBytes("wwwroot/dummy3.pdf"), now.AddDays(-15)),
            new (Guid.NewGuid(), "Voorstel Groene Ruimte", panel, panel.PanelId, Visibility.Prive, File.ReadAllBytes("wwwroot/dummy4.pdf"), now.AddDays(-10)),
            new (Guid.NewGuid(), "Burgerbevraging Mobiliteit", panel, panel.PanelId, Visibility.Publiek, File.ReadAllBytes("wwwroot/dummy5.pdf"), now.AddDays(-5)),
        };

        _context.Documents.AddRange(documents);
        _context.SaveChanges();
        #endregion
        
        
        
        _context.ChangeTracker.Clear();
    }
}