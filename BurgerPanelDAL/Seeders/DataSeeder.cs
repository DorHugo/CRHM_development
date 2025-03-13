using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;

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
        #region DefaultQuestion1

        var options = new List<Option>();
        options.Add(new Option("Ja"));
        options.Add(new Option("Nee"));
        var defaultQuestion1 = new Question("Wil je deelnemen aan deze panel?", options, null);
        _context.Questions.Add(defaultQuestion1);
        defaultQuestions.Add(defaultQuestion1);

        #endregion

        #region DefaultQuestion2

        options = new List<Option>();
        options.Add(new Option("Voornaam"));
        var defaultQuestion2 = new Question("Wat is je voornaam?", options, null);
        _context.Questions.Add(defaultQuestion2);
        defaultQuestions.Add(defaultQuestion2);
        
        #endregion
        #region DefaultQuestion3
        
        options = new List<Option>();
        options.Add(new Option("Achternaam"));
        var defaultQuestion3 = new Question("Wat is je achternaam?", options, null);
        _context.Questions.Add(defaultQuestion3);
        defaultQuestions.Add(defaultQuestion3);
        
        #endregion
        #region DefaultQuestion4
        
        options = new List<Option>();
        options.Add(new Option("Email"));
        var defaultQuestion4 = new Question("Wat is je email?", options, null);
        _context.Questions.Add(defaultQuestion4);
        defaultQuestions.Add(defaultQuestion4);
        
        #endregion
        #region DefaultQuestion5
        
        options = new List<Option>();
        options.Add(new Option("Man"));
        options.Add(new Option("Vrouw"));
        var defaultQuestion5 = new Question("Wat is je geslacht?", options, null);
        _context.Questions.Add(defaultQuestion5);
        defaultQuestions.Add(defaultQuestion5);
        
        #endregion
        #region DefaultQuestion6
        
        options = new List<Option>();
        options.Add(new Option("Geboortedatum"));
        var defaultQuestion6 = new Question("Wat is je geboortedatum?", options, null);
        _context.Questions.Add(defaultQuestion6);
        defaultQuestions.Add(defaultQuestion6);
        
        #endregion
        #region DefaultQuestion7
        
        options = new List<Option>();
        options.Add(new Option("Gemeente"));
        var defaultQuestion7 = new Question("In welke gemeente ben je woonachtig?", options, null);
        _context.Questions.Add(defaultQuestion7);
        defaultQuestions.Add(defaultQuestion7);
        
        #endregion
        _context.SaveChanges();
        #endregion

        #region QuestionGroups

        var recruitmentQuestionGroup = new List<QuestionGroup>();
        recruitmentQuestionGroup.Add(new QuestionGroup(){Questions = defaultQuestions});
        
        #endregion

        #region Organizations

        OrganizationClass organization = new OrganizationClass("TestOrganization");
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

        PanelClass panel = new PanelClass("Test", organization, phases);
        _context.Panels.Add(panel);
        _context.SaveChanges();
        
        #endregion

        #region Recruitments
        
        Recruitment recruitment1 = new Recruitment(panel, recruitmentQuestionGroup , new List<QuestionGroup>());
        _context.Recruitments.Add(recruitment1);
        _context.SaveChanges();
        
        #endregion
        
        _context.ChangeTracker.Clear();
    }
}