using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.DBContext_package;

public class BurgerPanelDbContext : IdentityDbContext<UserClass>
{
    public BurgerPanelDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<OrganizationClass> Organizations { get; set; }
    
    public DbSet<UserClass> Users { get; set; }
    public DbSet<Roles> Roles { get; set; }
    public DbSet<Code> Codes { get; set; }
    public DbSet<Recruitment> Recruitments { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<UsedQuestion> UsedQuestions { get; set; }
    public DbSet<UsedOption> UsedOptions { get; set; }
    public DbSet<QuestionGroup> QuestionGroups { get; set; }
    public DbSet<Phase> Phases { get; set; }
    public DbSet<Draw> Draws { get; set; }
    public DbSet<PanelClass> Panels { get; set; }
    public DbSet<PanelParticipant> PanelParticipants { get; set; }

    public DbSet<Option> Options { get; set; }

    public bool CreateDatabase(bool dropDatabase = false)
    {
        if (dropDatabase)
            Database.EnsureDeleted();

        return Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure PanelClass
        builder.Entity<PanelClass>(entity =>
        {
            entity.HasKey(p => p.PanelId);

            entity.HasOne(p => p.CurrentPhase)
                .WithMany()
                .HasForeignKey("CurrentPhaseId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            entity.HasMany(p => p.Phases)
                .WithOne()
                .HasForeignKey("PanelId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Phase
        builder.Entity<Phase>(entity =>
        {
            entity.HasKey(ph => ph.PhaseId);

            entity.HasOne<PanelClass>()
                .WithMany(p => p.Phases)
                .HasForeignKey("PanelId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure OrganizationUser
        builder.Entity<OrganizationUser>()
            .Property<Guid>("fkOrganizationId");

        builder.Entity<OrganizationUser>()
            .Property<string>("fkUserId");

        builder.Entity<PanelParticipant>()
            .HasKey("UserId", "PanelId");

        builder.Entity<PanelParticipant>()
            .Property(pp => pp.IsAnonymous)
            .IsRequired();

        builder.Entity<OrganizationUser>()
            .HasKey("fkOrganizationId", "fkUserId");

        builder.Entity<OrganizationUser>()
            .HasOne(ou => ou.Organization)
            .WithMany(o => o.OrganizationUsers)
            .HasForeignKey("fkOrganizationId");

        builder.Entity<OrganizationUser>()
            .HasOne(ou => ou.User)
            .WithOne(u => u.Organization)
            .HasForeignKey<OrganizationUser>("fkUserId");

        // Configure Roles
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

        builder.Entity<PanelLidRole>()
            .HasIndex(p => p.UniqueCode)
            .IsUnique();

        builder.Entity<QuestionGroup>(entity =>
        {
            entity.HasOne(qg => qg.Recruitment)
                .WithMany(r => r.DefaultQuestions)
                .HasForeignKey(qg => qg.RecruitmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<UsedQuestion>()
            .HasOne(uq => uq.QuestionGroup)
            .WithMany()
            .HasForeignKey(uq => uq.QuestionGroupId);

        builder.Entity<UsedOption>()
            .HasOne(uq => uq.Option)
            .WithMany()
            .HasForeignKey(uq => uq.OptionId);

        builder.Entity<Question>()
            .HasOne(q => q.QuestionGroup)
            .WithMany(qg => qg.Questions)
            .HasForeignKey(q => q.QuestionGroupId);

        builder.Entity<Option>()
            .HasOne(o => o.Question)
            .WithMany(q => q.Options)
            .HasForeignKey(o => o.QuestionId);

        builder.Entity<Code>()
            .HasKey(c => c.Value);

        builder.Entity<Code>()
            .HasOne(c => c.Group)
            .WithMany(g => g.Codes);

        builder.Entity<Question>(entity =>
        {
            entity.Ignore(q => q.Choices);

            entity.HasMany(q => q.Options)
                .WithOne(o => o.Question)
                .HasForeignKey(o => o.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.SharedTypeEntity<Dictionary<Guid, Option>>("QuestionChoice", entity =>
        {
            entity.ToTable("QuestionChoices");
            entity.Property<Guid>("QuestionId");
            entity.Property<Guid>("OptionId");
            entity.HasKey("QuestionId", "OptionId");

            entity.HasOne<Question>()
                .WithMany()
                .HasForeignKey("QuestionId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<Option>()
                .WithMany()
                .HasForeignKey("OptionId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Code>()
            .HasOne(c => c.Group)
            .WithMany()
            .HasForeignKey(c => c.GroupId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Code>(entity =>
        {
            entity.HasKey(c => c.Value);

            entity.Property(c => c.GroupId)
                .HasColumnName("QuestionGroupId");

            entity.HasOne(c => c.Group)
                .WithMany(g => g.Codes)
                .HasForeignKey(c => c.GroupId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<QuestionGroup>(entity =>
        {
            entity.HasOne(qg => qg.Recruitment)
                .WithMany(r => r.DefaultQuestions)
                .HasForeignKey(qg => qg.RecruitmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}