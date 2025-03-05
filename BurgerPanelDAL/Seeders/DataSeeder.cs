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
        #region DefaultQuestion1

        var options = new List<Option>();
        options.Add(new Option("Ja"));
        options.Add(new Option("Nee"));
        var defaultQuestion1 = new Question("Wil je deelnemen aan deze panel?", options, null);
        _context.Questions.Add(defaultQuestion1);

        #endregion
    }
}