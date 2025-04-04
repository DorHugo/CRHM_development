using BurgerPanelBL;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerImplementations;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.RepositoryImplementations;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDAL.Seeders;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets<Program>();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// Check whether to connect with Google database or use local one
if (builder.Configuration.GetValue<bool>("UsePostgres"))
{
    var connectionString = builder.Configuration.GetConnectionString("PostgresConnection") ??
                           throw new Exception("No or wrong connection string");
    builder.Services.AddDbContext<BurgerPanelDbContext>(options => options.UseNpgsql(connectionString));
}
else
{
    var connectionString = builder.Configuration.GetConnectionString("BurgerPanelDbContextConnection") ??
                           throw new InvalidOperationException(
                               "Connection string 'BurgerPanelDbContextConnection' not found.");
    builder.Services.AddDbContext<BurgerPanelDbContext>(optionsbuilder =>
        optionsbuilder.UseSqlite(connectionString));
}

builder.Services.AddRazorPages();

builder.Services.AddIdentity<UserClass, Roles>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.User.RequireUniqueEmail = false;
    })
    .AddEntityFrameworkStores<BurgerPanelDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddTransient<IEmailSender, MailSender>();
builder.Services.AddSingleton<CloudStorageService>();
builder.Services.AddScoped<DocumentProcessor>();
builder.Services.AddScoped<IAiManager, AiManager>();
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
builder.Services.AddScoped<IQuestionManager, QuestionManager>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IPanelManager, PanelManager>();
builder.Services.AddScoped<IPanelRepository, PanelRepository>();

builder.Services.AddScoped<ICodeManager, CodeManager>();
builder.Services.AddScoped<ICodeRepository, CodeRepository>();

//builder.WebHost.ConfigureKestrel(options => { options.ListenAnyIP(5000); });

var app = builder.Build();

// Code om database aan te maken, rollen en gebruikers in te vullen (seeding)
using (var scope = app.Services.CreateScope())
{
    var appDbContext = scope.ServiceProvider.GetService<BurgerPanelDbContext>();
    var userManager = scope.ServiceProvider.GetService<UserManager<UserClass>>();
    var roleManager = scope.ServiceProvider.GetService<RoleManager<Roles>>();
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

app.MapRazorPages();

app.Run();

public partial class Program
{
}