using Microsoft.AspNetCore.Identity;
using BurgerPanelBL;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerImplementations;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryImplementations;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDAL.Seeders;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// **Gebruik een omgevingsvariabele voor de database-connection string**
var connectionString = Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING") ??
                       builder.Configuration.GetConnectionString("BurgerPanelDbContextConnection") ??
                       throw new InvalidOperationException("No valid connection string found!");

// **Bepaal welke database wordt gebruikt (PostgreSQL of SQLite)**
if (builder.Configuration.GetValue<bool>("UsePostgres"))
{
    builder.Services.AddDbContext<BurgerPanelDbContext>(options => options.UseNpgsql(connectionString));
}
else
{
    builder.Services.AddDbContext<BurgerPanelDbContext>(options => options.UseSqlite(connectionString));
}  




// Voeg Identity toe voor de gebruikersauthenticatie
builder.Services.AddIdentity<UserClass, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.User.RequireUniqueEmail = false;
})
.AddEntityFrameworkStores<BurgerPanelDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<UserManager>();
builder.Services.AddScoped<IRecruitmentRepository, RecruitmentRepository>();
builder.Services.AddScoped<IQuestionGroupRepository, QuestionGroupRepository>();
builder.Services.AddScoped<IRecruitmentManager, RecruitmentManager>();
builder.Services.AddScoped<IQuestionGroupManager, QuestionGroupManager>();
builder.Services.AddScoped<IUsedQuestionManager, UsedQuestionManager>();
builder.Services.AddScoped<IUsedQuestionRepository, UsedQuestionRepository>();
builder.Services.AddScoped<IOptionManager, OptionManager>();
builder.Services.AddScoped<IOptionRepository, OptionRepository>();
builder.Services.AddScoped<IManager<Option>, UsedQuestionManager>();
builder.Services.AddScoped<IManager<Option>, OptionManager>();

var app = builder.Build();

// Code om database aan te maken, rollen en gebruikers in te vullen (seeding)
using (var scope = app.Services.CreateScope())
{
    var appDbContext = scope.ServiceProvider.GetService<BurgerPanelDbContext>();
    var userManager = scope.ServiceProvider.GetService<UserManager<UserClass>>();
    var roleManager = scope.ServiceProvider.GetService<RoleManager<IdentityRole>>();
    const bool dropDatabase = true;
    
    if (dropDatabase)
        appDbContext.Database.EnsureDeleted();

    var isDbCreated = appDbContext.Database.EnsureCreated(); // Code First-trigger
    if (isDbCreated)
    {
        var userSeeder = new UserSeeder(userManager, roleManager);
        await userSeeder.SeedAsync();
        var dataSeeder = new DataSeeder(appDbContext);
        dataSeeder.Seed();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

public partial class Program { }
