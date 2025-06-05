using System.Text.Json;
using System.Text.Json.Serialization;
using BurgerPanelBL;
using BurgerPanelBL.ManagerImplementations;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelBL.ProvinciesInCijfersApi;
using BurgerPanelDAL;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.RepositoryImplementations;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDAL.Seeders;
using BurgerPanelDomain;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Middleware;
using BurgerPanelUI_MVC.Services;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Microsoft.AspNetCore.DataProtection;

Env.Load("/etc/burgerpanel/.env");


var builder = WebApplication.CreateBuilder(args);

// === Secret Manager ophalen ===
var smtpSettingsJson = await SecretManagerService.GetSecretAsync("smtp-settings");
var smtpSettings = JsonSerializer.Deserialize<SmtpSettings>(smtpSettingsJson);

builder.Services.Configure<SmtpSettings>(options =>
{
    options.Host = smtpSettings.Host;
    options.Port = smtpSettings.Port;
    options.Username = smtpSettings.Username;
    options.Password = smtpSettings.Password;
    options.From = smtpSettings.From;
});

var provincieApiKey = await SecretManagerService.GetSecretAsync("provincie-api-key");
builder.Configuration["ApiKeyProvinciesInCijfers"] = provincieApiKey;

var geminiApiKey = await SecretManagerService.GetSecretAsync("gemini-api-key");
builder.Configuration["GEMINI_API_KEY"] = geminiApiKey;

var ollamaBaseUrl = await SecretManagerService.GetSecretAsync("ollama-base-url");
builder.Configuration["Ollama:BaseUrl"] = ollamaBaseUrl;

// === PostgreSQL connectie via environment ===
var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
                       ?? throw new InvalidOperationException("DB_CONNECTION_STRING not found.");

builder.Services.AddDbContext<BurgerPanelDbContext>(options =>
    options.UseNpgsql(connectionString));
/*
var connectionString = builder.Configuration.GetConnectionString("BurgerPanelDbContextConnection") ??
                       throw new InvalidOperationException(
                           "Connection string 'BurgerPanelDbContextConnection' not found.");
builder.Services.AddDbContext<BurgerPanelDbContext>(optionsbuilder =>
    optionsbuilder.UseSqlite(connectionString));
*/

// === Services en dependencies ===
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();
builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();

builder.Services.AddIdentity<UserClass, Roles>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.User.RequireUniqueEmail = false;
    })
    .AddEntityFrameworkStores<BurgerPanelDbContext>()
    .AddDefaultTokenProviders()
    .AddUserStore<ApplicationUserStore>()
    .AddSignInManager<MultiTenantSigninManager>();


var redisConn = Environment.GetEnvironmentVariable("ConnectionStrings__Redis")
                ?? throw new InvalidOperationException("Redis connection string not found.");
var redis = ConnectionMultiplexer.Connect(redisConn);


builder.Services.AddDataProtection()
    .PersistKeysToStackExchangeRedis(redis, "BurgerPanel-DataProtection-Keys")
    .SetApplicationName("BurgerPanel");


builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConn;
    options.InstanceName = "BurgerPanel:";
});
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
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
    client.Timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue<double>("Gemini:Timeout", 90));
});

// === Dependency Injection ===
builder.Services.AddScoped<TenantContext>();
builder.Services.AddScoped<LoggerFactory>();
builder.Services.AddScoped<UserManager>();
builder.Services.AddScoped<IAiManager, AiManager>();
builder.Services.AddScoped<IOptionRepository, OptionRepository>();
builder.Services.AddScoped<IQuestionGroupRepository, QuestionGroupRepository>();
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
builder.Services.AddScoped<IOptionManager, OptionManager>();
builder.Services.AddScoped<IQuestionGroupManager, QuestionGroupManager>();
builder.Services.AddScoped<IProvincieInCijfersApiClient, ProvincieInCijfersApiClient>();
builder.Services.AddScoped<ProvincieInCijfersManager>();
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<ITenantManager, TenantManager>();
builder.Services.AddScoped<IWebTextStorageRepository, WebTextStorageRepository>();
builder.Services.AddScoped<IWebTextStorageManager, WebTextStorageManager>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<ITicketManager, TicketManager>();
builder.Services.AddScoped<IPanelLidRepository, PanelLidRepository>();
builder.Services.AddScoped<IPanelLidManager, PanelLidManager>();

builder.Services
    .AddTenantContext()
    .AddScoped<TenantMiddleware>();

builder.Services.AddTenantContext();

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

//TODO remove this when final deployment
app.UseDeveloperExceptionPage();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetService<BurgerPanelDbContext>();
    var userManager = scope.ServiceProvider.GetService<UserManager<UserClass>>();
    var roleManager = scope.ServiceProvider.GetService<RoleManager<Roles>>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    const bool dropDatabase = true;

    if (dropDatabase)
        dbContext?.Database.EnsureDeleted();

    if (dbContext?.Database.EnsureCreated() == true)
    {
        var userSeeder = new UserSeeder(userManager, roleManager, dbContext);
        await userSeeder.SeedAsync(config);
        var dataSeeder = new DataSeeder(dbContext,userManager);
        await dataSeeder.Seed(config);
        var webDataSeeder = new WebTextSeeder(dbContext);
        webDataSeeder.Seed();
    }
}

// === Middleware pipeline ===
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// app.UseHttpsRedirection(); // Tijdelijk uitgeschakeld

app.UseStaticFiles();
app.UseSession();
app.UseMiddleware<TenantMiddleware>();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// === Extra endpoints ===
app.MapGet("/_health", () => Results.Ok("Healthy"));
app.MapGet("/", context =>
{
    context.Response.Redirect("/home/index");
    return Task.CompletedTask;
});

app.MapControllers();

// === Routing ===
app.MapControllerRoute(
    "default",
    "{controller=Home}/{action=Index}/{id?}");

// Special route for when the tenant is in the URL path
app.MapControllerRoute(
    "tenant",
    "{tenant}/{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();
app.Run();

public partial class Program
{
}