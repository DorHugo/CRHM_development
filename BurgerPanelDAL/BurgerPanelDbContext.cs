using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL;

public class BurgerPanelDbContext : IdentityDbContext<UserClass>
{
    public BurgerPanelDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<UserClass> Users { get; set; }
    public DbSet<Roles> Roles { get; set; }
}