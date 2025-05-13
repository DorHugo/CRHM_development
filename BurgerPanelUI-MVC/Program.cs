using System.Security.Claims;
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
using Google.Apis.Auth;
using Google.Apis.Auth.AspNetCore3;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

Env.Load("/etc/burgerpanel/.env");


var builder = WebApplication.CreateBuilder(args);
/*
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
*/
var connectionString = builder.Configuration.GetConnectionString("BurgerPanelDbContextConnection") ??
                       throw new InvalidOperationException(
                           "Connection string 'BurgerPanelDbContextConnection' not found.");
builder.Services.AddDbContext<BurgerPanelDbContext>(optionsbuilder =>
    optionsbuilder.UseSqlite(connectionString));


// === Services en dependencies ===
builder.Services.AddControllersWithViews();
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

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "BurgerPanel:";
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

/*builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.MinimumSameSitePolicy = SameSiteMode.Lax;
    options.Secure = CookieSecurePolicy.SameAsRequest;

    // Critical fix for OAuth flows
    options.OnAppendCookie = cookieContext =>
    {
        if (cookieContext.CookieName.Contains(".AspNetCore.Correlation."))
        {
            cookieContext.CookieOptions.SameSite = SameSiteMode.None;
            cookieContext.CookieOptions.Secure = true;
        }
    };

    options.OnDeleteCookie = cookieContext =>
    {
        if (cookieContext.CookieName.Contains(".AspNetCore.Correlation."))
        {
            cookieContext.CookieOptions.SameSite = SameSiteMode.None;
            cookieContext.CookieOptions.Secure = true;
        }
    };
});*/

/*builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
    })
    .AddCookie()
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
        options.SignInScheme = IdentityConstants.ExternalScheme;

        // Fix: Explicitly set the callback path to match the redirect URI
        options.CallbackPath = "/signin-google";

        // Critical settings for OAuth state
        options.CorrelationCookie.SameSite = SameSiteMode.None;
        options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
        options.CorrelationCookie.Path = "/"; // Ensure cookie is accessible everywhere

        options.SaveTokens = true;
    });*/

builder.Services
    .AddAuthentication(o =>
    {
        o.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        o.DefaultChallengeScheme = GoogleOpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie()
    /*.AddGoogleOpenIdConnect(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
        options.CallbackPath = "/signin-google";
        
        options.CorrelationCookie.SameSite   = SameSiteMode.None;
        options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;

        options.NonceCookie.SameSite   = SameSiteMode.None;
        options.NonceCookie.SecurePolicy = CookieSecurePolicy.Always;

        options.Events = new OpenIdConnectEvents
        {
            OnTokenValidated = async ctx =>
            {
                var userMgr = ctx.HttpContext.RequestServices.GetRequiredService<UserManager<UserClass>>();
                var signInMgr = ctx.HttpContext.RequestServices.GetRequiredService<SignInManager<UserClass>>();

                var googleSub = ctx.Principal.FindFirstValue("sub");
                var email = ctx.Principal.FindFirstValue(ClaimTypes.Email);

                var user = await userMgr.FindByLoginAsync("Google", googleSub)
                           ?? new UserClass { UserName = email, Email = email };

                if (user.Id == null)
                    await userMgr.CreateAsync(user);

                await userMgr.AddLoginAsync(user, new UserLoginInfo("Google", googleSub, "Google"));

                var principal = await signInMgr.CreateUserPrincipalAsync(user);

                await ctx.HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal
                );
            }
        };
    })*/;


builder.Services
    .AddTenantContext()
    .AddScoped<TenantMiddleware>();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

TenantContextAccessorExtensions.AddTenantContext(builder.Services);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.MinimumSameSitePolicy = SameSiteMode.None;
    options.Secure = CookieSecurePolicy.Always;
    options.CheckConsentNeeded = _ => false;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.Cookie.Name = "Identity.Cookie";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.LoginPath = "/Identity/Account/Login";
    options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
    options.SlidingExpiration = true;
});

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(@"Keys"))
    .SetApplicationName("YourAppName");

var app = builder.Build();

// === Seeding ===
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
        var userSeeder = new UserSeeder(userManager, roleManager);
        await userSeeder.SeedAsync(config);
        var dataSeeder = new DataSeeder(dbContext);
        dataSeeder.Seed(config);
    }
}

// === Middleware pipeline ===
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseSession();
app.UseMiddleware<TenantMiddleware>();
app.UseRouting();
app.UseCookiePolicy();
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
    name: "default",
    "{controller=Home}/{action=Index}/{id?}");

// Special route for when the tenant is in the URL path
app.MapControllerRoute(
    "tenant",
    "{tenant}/{controller=Home}/{action=Index}/{id?}");

app.MapPost("/signin-google", async (HttpContext ctx) =>
{
    // 1) Read the form payload
    if (!ctx.Request.HasFormContentType)
        return Results.BadRequest();

    var form = await ctx.Request.ReadFormAsync();
    var credential = form["credential"].FirstOrDefault();
    if (string.IsNullOrEmpty(credential))
        return Results.BadRequest();

    // 2) Validate the ID token
    GoogleJsonWebSignature.Payload payload;
    try
    {
        payload = await GoogleJsonWebSignature.ValidateAsync(credential, new GoogleJsonWebSignature.ValidationSettings
        {
            Audience = new[] { builder.Configuration["Authentication:Google:ClientId"] }
        });
    }
    catch (InvalidJwtException)
    {
        return Results.Unauthorized();
    }

    // 3) Lookup or create your local user
    var userMgr   = ctx.RequestServices.GetRequiredService<UserManager<UserClass>>();
    var signInMgr = ctx.RequestServices.GetRequiredService<SignInManager<UserClass>>();
    var roleManager = ctx.RequestServices.GetRequiredService<RoleManager<Roles>>();
    var email     = payload.Email;
    var sub       = payload.Subject;       // Google's unique user ID

    var user = await userMgr.FindByLoginAsync("Google", sub)
               ?? await userMgr.FindByEmailAsync(email);

    if (user == null)
    {
        user = new UserClass { UserName = email, Email = email, TenantId = "Default", Role = Role.Burger, Roles = await roleManager.FindByNameAsync("Burger") ?? new BurgerRole()};
        var createRes = await userMgr.CreateAsync(user);
        if (!createRes.Succeeded) return Results.Problem("Could not create user");
        await userMgr.AddLoginAsync(user, new UserLoginInfo("Google", sub, "Google"));
    }
    else if (!await userMgr.GetLoginsAsync(user)
                        .ContinueWith(t => t.Result.Any(li => li.LoginProvider == "Google" && li.ProviderKey == sub)))
    {
        await userMgr.AddLoginAsync(user, new UserLoginInfo("Google", sub, "Google"));
    }

    // 4) Build the cookie principal & sign in
    await signInMgr.SignInAsync(user, isPersistent: true);

    // 5) Redirect to your home page (or wherever)
    return Results.Redirect("/");
});

app.MapRazorPages();
app.Run();

public partial class Program
{
}