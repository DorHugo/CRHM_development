using System.Text.Json;
using System.Text.Json.Serialization;
using BurgerPanelBL;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerImplementations;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelBL.ProvinciesInCijfersApi;
using BurgerPanelDAL;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.RepositoryImplementations;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDAL.Seeders;
using BurgerPanelDomain;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Middleware;
using BurgerPanelUI_MVC.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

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
    builder.Services.AddDbContext<BurgerPanelDbContext>(options =>
        options.UseSqlite(connectionString)
            //.EnableSensitiveDataLogging()
            .LogTo(Console.WriteLine, LogLevel.Information));
}

builder.Services.AddRazorPages();

builder.Services.AddIdentity<UserClass, Roles>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.User.RequireUniqueEmail = false;
    })
    .AddEntityFrameworkStores<BurgerPanelDbContext>()
    .AddDefaultTokenProviders()
    .AddUserStore<ApplicationUserStore>()
    .AddSignInManager<MultiTenantSigninManager>();


builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "BurgerPanel:";
});
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpClient<IProvincieInCijfersApiClient, ProvincieInCijfersApiClient>((provider, client) =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    client.BaseAddress = new Uri("https://provincies.incijfers.be/");
    client.DefaultRequestHeaders.Add("apikey", config["ApiKeyProvinciesInCijfers"]);
});

builder.Services.AddTransient<IEmailSender, MailSender>();
builder.Services.AddSingleton<CloudStorageService>();
builder.Services.AddScoped<DocumentProcessor>();
builder.Services.AddHttpClient("Ollama", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Ollama:BaseUrl"]);
    client.Timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue<double>("Ollama:Timeout"));
});

builder.Services.AddHttpClient("Gemini", client =>
{
    client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
    client.Timeout = TimeSpan.FromSeconds(90);
});
builder.Services.AddScoped<TenantContext>();
builder.Services.AddScoped<UserManager>();
builder.Services.AddScoped<OptionRepository>();
builder.Services.AddScoped<QuestionGroupRepository>();
builder.Services.AddScoped<IRecruitmentRepository, RecruitmentRepository>();
builder.Services.AddScoped<IQuestionGroupRepository, QuestionGroupRepository>();
builder.Services.AddScoped<IRecruitmentManager, RecruitmentManager>();
builder.Services.AddScoped<IUsedQuestionRepository, UsedQuestionRepository>();
builder.Services.AddScoped<IOptionRepository, OptionRepository>();
builder.Services.AddScoped<IQuestionManager, QuestionManager>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IPanelManager, PanelManager>();
builder.Services.AddScoped<IPanelRepository, PanelRepository>();
builder.Services.AddScoped<ICodeManager, CodeManager>();
builder.Services.AddScoped<ICodeRepository, CodeRepository>();
builder.Services.AddScoped<IFacilitationManager, FacilitationManager>();
builder.Services.AddScoped<IFaciliationRepository, FacilitationRepository>();
builder.Services.AddScoped<IOrganizationManager, OrganizationManager>();
builder.Services.AddScoped<IOrganizationRepository, OrganizationRepository>();
builder.Services.AddScoped(typeof(IManager<Option>), typeof(BaseManager<Option, OptionRepository>));
builder.Services.AddScoped(typeof(IManager<QuestionGroup>),
    typeof(BaseManager<QuestionGroup, QuestionGroupRepository>));
builder.Services.AddScoped<IProvincieInCijfersApiClient, ProvincieInCijfersApiClient>();
builder.Services.AddScoped<ProvincieInCijfersManager>();
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<ITenantManager, TenantManager>();

builder.Services
    .AddTenantContext()
    .AddScoped<TenantMiddleware>();

TenantContextAccessorExtensions.AddTenantContext(builder.Services);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });


builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.Cookie.Name = "Identity.Cookie";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.LoginPath = "/Identity/Account/Login";
    // ReturnUrlParameter requires
    //using Microsoft.AspNetCore.Authentication.Cookies;
    options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
    options.SlidingExpiration = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var appDbContext = scope.ServiceProvider.GetService<BurgerPanelDbContext>();
    var userManager = scope.ServiceProvider.GetService<UserManager<UserClass>>();
    var roleManager = scope.ServiceProvider.GetService<RoleManager<Roles>>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    const bool dropDatabase = true;

    if (dropDatabase)
        appDbContext.Database.EnsureDeleted();

    var isDbCreated = appDbContext.Database.EnsureCreated(); // Code First-trigger
    if (isDbCreated)
    {
        var userSeeder = new UserSeeder(userManager, roleManager);
        await userSeeder.SeedAsync(config);
        var dataSeeder = new DataSeeder(appDbContext);
        dataSeeder.Seed(config);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseDeveloperExceptionPage();

app.UseSession();
app.UseMiddleware<TenantMiddleware>();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
/*app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");*/
app.MapRazorPages();

app.UseEndpoints(endpoints =>
{
    // This is important for attribute routing
    endpoints.MapControllers();

    // Your conventional routes
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");
});

app.MapControllerRoute(
    name: "default",
    pattern: "{__tenant__?}/{controller=Home}/{action=Index}/{id?}");

app.Run();

public partial class Program
{
}