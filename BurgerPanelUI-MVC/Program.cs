using BurgerPanelDAL;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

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

builder.Services.AddIdentity<UserClass, Roles>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.User.RequireUniqueEmail = false;
    })
    .AddEntityFrameworkStores<BurgerPanelDbContext>()
    .AddDefaultTokenProviders();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var appDbContext = scope.ServiceProvider.GetService<BurgerPanelDbContext>();
    const bool dropDatabase = true;
    if (dropDatabase)
        appDbContext.Database.EnsureDeleted();
    var isDbCreated = appDbContext.Database.EnsureCreated(); // Code First-trigger
    if (isDbCreated)
    {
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