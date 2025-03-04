using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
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
    public DbSet<Recruitment> Recruitments { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<QuestionGroup> QuestionGroups { get; set; }
    public DbSet<Draw> Draws { get; set; }
    public DbSet<PanelClass> Panels { get; set; }
    public DbSet<PanelParticipant> PanelParticipants { get; set; }

    public bool CreateDatabase(bool dropDatabase = false)
    {
        if (dropDatabase)
            Database.EnsureDeleted();

        return Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<OrganizationUser>().Property<Guid>("fkOrganizationId");
        builder.Entity<OrganizationUser>().Property<string>("fkUserId");

        builder.Entity<Recruitment>()
            .HasMany(r => r.DefaultQuestions)
            .WithMany(qg => qg.RecruitmentsWithDefaultQuestions)
            .UsingEntity(j => j.ToTable("RecruitmentDefaultQuestions"));

        builder.Entity<Recruitment>()
            .HasMany(r => r.ExtraQuestions)
            .WithMany(qg => qg.RecruitmentsWithExtraQuestions)
            .UsingEntity(j => j.ToTable("RecruitmentExtraQuestions"));

        builder.Entity<PanelParticipant>()
            .HasKey("UserId", "PanelId");

        builder.Entity<PanelParticipant>()
            .Property(pp => pp.IsAnonymous)
            .IsRequired();

        builder.Entity<PanelParticipant>()
            .Property(pp => pp.IsAnonymous)
            .IsRequired();

        builder.Entity<OrganizationUser>().HasKey("fkOrganizationId", "fkUserId");

        builder.Entity<OrganizationUser>()
            .HasOne(ou => ou.Organization)
            .WithMany(o => o.OrganizationUsers)
            .HasForeignKey("fkOrganizationId");

        builder.Entity<OrganizationUser>()
            .HasOne(ou => ou.User)
            .WithOne(u => u.Organization)
            .HasForeignKey<OrganizationUser>("fkUserId");

        builder.Entity<Roles>()
            .HasDiscriminator<string>("RoleType")
            .HasValue<AdminRole>("Admin")
            .HasValue<BurgerRole>("Burger")
            .HasValue<PanelLidRole>("PanelLid")
            .HasValue<OrganisatieRole>("Organisatie");

        builder.Entity<UserClass>()
            .HasOne(u => u.Roles)
            .WithMany()
            .HasForeignKey("RoleId");

        builder.Entity<Question>()
            .HasMany(q => q.Answers)
            .WithOne()
            .HasForeignKey(qo => qo.QuestionId);

        builder.Entity<QuestionOption>()
            .HasOne(qo => qo.Option)
            .WithMany()
            .HasForeignKey(qo => qo.OptionId);

        //Last failsafe to ensure that the Unique Code is indeed unique
        builder.Entity<PanelLidRole>().HasIndex(p => p.UniqueCode).IsUnique();
    }
}