using System.Linq.Expressions;
using BurgerPanelDomain;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace BurgerPanelDAL.DBContext_package;

public class BurgerPanelDbContext(DbContextOptions options, TenantContext tenantContext)
    : IdentityDbContext<UserClass>(options)
{
    public DbSet<OrganizationClass?> Organizations { get; set; }

    public DbSet<Tenant> Tenants { get; set; }
    public override DbSet<UserClass> Users { get; set; }
    public DbSet<Roles> Roles { get; set; }
    public DbSet<Code> Codes { get; set; }
    public DbSet<Recruitment> Recruitments { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<UsedQuestion> UsedQuestions { get; set; }
    public DbSet<QuestionGroup> QuestionGroups { get; set; }
    public DbSet<Phase> Phases { get; set; }
    public DbSet<Draw> Draws { get; set; }
    public DbSet<Enquete> Enquetes { get; set; }

    public DbSet<Document> Documents { get; set; }
    public DbSet<PanelClass> Panels { get; set; }
    public DbSet<PanelParticipant> PanelParticipants { get; set; }
    public DbSet<Recommendation> Recommendations { get; set; }
    public DbSet<Option> Options { get; set; }
    public DbSet<Facilitation> Facilitations { get; set; }

    public string TenantId => tenantContext.Tenant.Id;

    /// <summary>
    ///     Creates a new database
    /// </summary>
    /// <param name="dropDatabase"></param>
    /// <returns></returns>
    public bool CreateDatabase(bool dropDatabase = false)
    {
        if (dropDatabase)
            Database.EnsureDeleted();

        return Database.EnsureCreated();
    }

    /// <summary>
    ///     Maps the relations and makes the tenancy for the database
    /// </summary>
    /// <param name="builder"></param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        #region Tenancy

        var tenantedModels = builder.Model.GetEntityTypes()
            .Where(entity => typeof(ITenanted).IsAssignableFrom(entity.ClrType));

        foreach (var tenantedModel in tenantedModels)
        {
            builder.Entity(tenantedModel.ClrType)
                .HasQueryFilter<ITenanted>(e => e.TenantId == TenantId)
                .HasIndex(nameof(ITenanted.TenantId));
            builder.Entity(tenantedModel.ClrType)
                .Property(nameof(ITenanted.TenantId))
                .IsRequired()
                .HasValueGenerator<TenantIdValueGenerator>();
        }

        builder.ApplyConfigurationsFromAssembly(typeof(BurgerPanelDbContext).Assembly);

        #endregion

        base.OnModelCreating(builder);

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

            entity.HasOne(p => p.Enquete)
                .WithOne()
                .HasForeignKey<Enquete>("PanelId")
                .IsRequired(false);
        });

        builder.Entity<Enquete>()
            .HasKey(e => e.EnqueteId);

        builder.Entity<Enquete>()
            .HasMany(q => q.Questions)
            .WithOne(q => q.Enquete)
            .HasForeignKey("EnqueteId")
            .IsRequired(false);

        builder.Entity<Enquete>()
            .Property<Guid>("PanelId");

        builder.Entity<Phase>(entity =>
        {
            entity.HasKey(ph => ph.PhaseId);

            entity.HasOne<PanelClass>()
                .WithMany(p => p.Phases)
                .HasForeignKey("PanelId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<OrganizationUser>().Property<Guid>("fkOrganizationId");
        builder.Entity<OrganizationUser>().Property<string>("fkUserId");

        builder.Entity<PanelParticipant>()
            .HasKey("UserId", "PanelId");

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

        builder.Entity<UsedQuestion>()
            .Property<Guid>("QuestionId");

        builder.Entity<UsedQuestion>()
            .Property<Guid>("OptionId");

        builder.Entity<UsedQuestion>()
            .HasKey("UsedQuestionId", "QuestionId", "OptionId");

        builder.Entity<UsedQuestion>()
            .HasOne(uq => uq.Question)
            .WithMany()
            .HasForeignKey("QuestionId");

        builder.Entity<UsedQuestion>()
            .HasOne(uq => uq.QuestionGroup)
            .WithMany()
            .IsRequired(false)
            .HasForeignKey("QuestionGroupId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UsedQuestion>()
            .HasOne(uq => uq.Option)
            .WithMany()
            .HasForeignKey("OptionId");

        builder.Entity<UsedQuestion>()
            .HasOne(os => os.User)
            .WithMany()
            .HasForeignKey("UserId")
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);


        builder.Entity<Question>()
            .HasOne(q => q.QuestionGroup)
            .WithMany(qg => qg.Questions)
            .HasForeignKey(q => q.QuestionGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Option>()
            .HasOne(q => q.Question)
            .WithMany(op => op.Options)
            .HasForeignKey(q => q.QuestionId);

        builder.Entity<QuestionGroup>()
            .HasOne(qg => qg.Recruitment)
            .WithMany(r => r.DefaultQuestionsGroups)
            .HasForeignKey(qg => qg.RecruitmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Code>()
            .HasKey(c => c.Value);

        builder.Entity<Code>()
            .HasOne(c => c.Group)
            .WithMany(g => g.Codes);

        builder.Entity<Question>()
            .Ignore(q => q.Choices);

        builder.Entity<Facilitation>()
            .HasOne(f => f.Organization)
            .WithMany(o => o.Facilitations)
            .HasForeignKey(f => f.OrganizationId);

        builder.Entity<Facilitation>()
            .HasOne(f => f.Panel)
            .WithMany(o => o.Facilitations)
            .HasForeignKey(f => f.PanelId);

        builder.Entity<Facilitation>()
            .Property(f => f.Meeting)
            .HasConversion<string>();

        builder.Entity<OrganizationClass>()
            .HasOne(o => o.ContactPersoon)
            .WithMany()
            .HasForeignKey(o => o.ContactPersoonId);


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
    }
}

public static class QueryFilterExtensions
{
    public static EntityTypeBuilder HasQueryFilter<TInterface>(this EntityTypeBuilder entityTypeBuilder,
        Expression<Func<TInterface, bool>> filterExpression)
    {
        var param = Expression.Parameter(entityTypeBuilder.Metadata.ClrType);
        var body = ReplacingExpressionVisitor.Replace(filterExpression.Parameters.Single(), param,
            filterExpression.Body);

        var lambdaExpression = Expression.Lambda(body, param);

        return entityTypeBuilder.HasQueryFilter(lambdaExpression);
    }
}

public class TenantIdValueGenerator : ValueGenerator<string>
{
    public override bool GeneratesTemporaryValues { get; }
        = false;

    public override string Next(EntityEntry entry)
    {
        if (entry is { Entity: ITenanted, Context: BurgerPanelDbContext appDbContext }) return appDbContext.TenantId;

        throw new InvalidOperationException("Could not generate a new TenantId");
    }
}