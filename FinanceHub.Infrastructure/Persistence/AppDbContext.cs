using System.Linq.Expressions;
using FinanceHub.Domain.Accounting;
using FinanceHub.Domain.Audit;
using FinanceHub.Domain.Banking;
using FinanceHub.Domain.Billing;
using FinanceHub.Domain.Common;
using FinanceHub.Domain.Core;
using FinanceHub.Domain.Integration;
using FinanceHub.Domain.Ui;
using FinanceHub.Infrastructure.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinanceHub.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext.
/// - Tüm tablolar schema bazlı map edilir (core/ui/banking/integration/...).
/// - Soft delete global filter uygulanır (AuditableEntity).
/// - RowVersion concurrency token olarak işaretlenir.
/// - Identity tabloları auth schema’ya taşınır.
/// </summary>
public class AppDbContext
    : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // core
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<FinanceHub.Domain.Core.TimeZone> TimeZones => Set<FinanceHub.Domain.Core.TimeZone>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<UserPreference> UserPreferences => Set<UserPreference>();

    // ui
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<MenuItemTranslation> MenuItemTranslations => Set<MenuItemTranslation>();
    public DbSet<FormDefinition> FormDefinitions => Set<FormDefinition>();
    public DbSet<FormFieldDefinition> FormFieldDefinitions => Set<FormFieldDefinition>();
    public DbSet<FormFieldTranslation> FormFieldTranslations => Set<FormFieldTranslation>();

    // integration
    public DbSet<Provider> Providers => Set<Provider>();
    public DbSet<CompanyIntegration> CompanyIntegrations => Set<CompanyIntegration>();
    public DbSet<CompanyIntegrationSecret> CompanyIntegrationSecrets => Set<CompanyIntegrationSecret>();
    public DbSet<CompanyIntegrationScope> CompanyIntegrationScopes => Set<CompanyIntegrationScope>();
    public DbSet<WebhookEvent> WebhookEvents => Set<WebhookEvent>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    // banking
    public DbSet<Bank> Banks => Set<Bank>();
    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
    public DbSet<BankTransaction> BankTransactions => Set<BankTransaction>();

    // accounting
    public DbSet<ChartOfAccount> ChartOfAccounts => Set<ChartOfAccount>();
    public DbSet<MappingRule> MappingRules => Set<MappingRule>();
    public DbSet<TransferAttempt> TransferAttempts => Set<TransferAttempt>();

    // billing
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();
    public DbSet<PaymentLink> PaymentLinks => Set<PaymentLink>();
    public DbSet<Payment> Payments => Set<Payment>();

    // audit
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // ===== Identity tablolarını auth schema'ya taşı =====
        b.Entity<AppUser>().ToTable("Users", "auth");
        b.Entity<IdentityRole<Guid>>().ToTable("Roles", "auth");
        b.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles", "auth");
        b.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims", "auth");
        b.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins", "auth");
        b.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims", "auth");
        b.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens", "auth");

        // ===== Schemas (Domain tabloları) =====
        b.Entity<Company>().ToTable("Companies", "core");
        b.Entity<Country>().ToTable("Countries", "core");
        b.Entity<Currency>().ToTable("Currencies", "core");
        b.Entity<FinanceHub.Domain.Core.TimeZone>().ToTable("TimeZones", "core");
        b.Entity<Language>().ToTable("Languages", "core");
        b.Entity<UserPreference>().ToTable("UserPreferences", "core");

        b.Entity<MenuItem>().ToTable("MenuItems", "ui");
        b.Entity<MenuItemTranslation>().ToTable("MenuItemTranslations", "ui");
        b.Entity<FormDefinition>().ToTable("FormDefinitions", "ui");
        b.Entity<FormFieldDefinition>().ToTable("FormFieldDefinitions", "ui");
        b.Entity<FormFieldTranslation>().ToTable("FormFieldTranslations", "ui");

        b.Entity<Provider>().ToTable("Providers", "integration");
        b.Entity<CompanyIntegration>().ToTable("CompanyIntegrations", "integration");
        b.Entity<CompanyIntegrationSecret>().ToTable("CompanyIntegrationSecrets", "integration");
        b.Entity<CompanyIntegrationScope>().ToTable("CompanyIntegrationScopes", "integration");
        b.Entity<WebhookEvent>().ToTable("WebhookEvents", "integration");
        b.Entity<OutboxMessage>().ToTable("OutboxMessages", "integration");

        b.Entity<Bank>().ToTable("Banks", "banking");
        b.Entity<BankAccount>().ToTable("BankAccounts", "banking");
        b.Entity<BankTransaction>().ToTable("BankTransactions", "banking");

        b.Entity<ChartOfAccount>().ToTable("ChartOfAccounts", "accounting");
        b.Entity<MappingRule>().ToTable("MappingRules", "accounting");
        b.Entity<TransferAttempt>().ToTable("TransferAttempts", "accounting");

        b.Entity<Invoice>().ToTable("Invoices", "billing");
        b.Entity<InvoiceLine>().ToTable("InvoiceLines", "billing");
        b.Entity<PaymentLink>().ToTable("PaymentLinks", "billing");
        b.Entity<Payment>().ToTable("Payments", "billing");

        b.Entity<AuditLog>().ToTable("AuditLogs", "audit");

        // ===== RowVersion concurrency =====
        foreach (var entityType in b.Model.GetEntityTypes())
        {
            var rv = entityType.FindProperty(nameof(AuditableEntity.RowVersion));
            if (rv is not null)
            {
                rv.IsConcurrencyToken = true;
                rv.ValueGenerated = Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.OnAddOrUpdate;
            }
        }

        // ===== Soft delete global filter =====
        ApplySoftDeleteFilters(b);

        // ===== String length & indexes (kurumsal kritik) =====
        b.Entity<Language>(e =>
        {
            e.Property(x => x.CultureName).HasMaxLength(10).IsRequired();
            e.Property(x => x.TwoLetterIso).HasMaxLength(2).IsRequired();
            e.HasIndex(x => x.CultureName).IsUnique();
        });

        b.Entity<Currency>(e =>
        {
            e.Property(x => x.Code).HasMaxLength(3).IsRequired();
            e.Property(x => x.Symbol).HasMaxLength(5).IsRequired();
            e.HasIndex(x => x.Code).IsUnique();
        });

        b.Entity<Country>(e =>
        {
            e.Property(x => x.Iso2).HasMaxLength(2).IsRequired();
            e.Property(x => x.Iso3).HasMaxLength(3);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.HasIndex(x => x.Iso2).IsUnique();
        });

        b.Entity<Company>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.TaxNo).HasMaxLength(50);
            e.HasIndex(x => x.Name);
        });

        b.Entity<MenuItem>(e =>
        {
            e.Property(x => x.MenuKey).HasMaxLength(100).IsRequired();
            e.Property(x => x.Route).HasMaxLength(300);
            e.Property(x => x.Icon).HasMaxLength(100);
            e.Property(x => x.PermissionKey).HasMaxLength(100);

            e.HasIndex(x => new { x.CompanyId, x.MenuKey }).IsUnique();
            e.HasIndex(x => new { x.CompanyId, x.ParentId, x.SortOrder });
        });

        b.Entity<MenuItemTranslation>(e =>
        {
            e.Property(x => x.Text).HasMaxLength(200).IsRequired();
            e.HasIndex(x => new { x.MenuItemId, x.LanguageId }).IsUnique();
        });

        b.Entity<FormDefinition>(e =>
        {
            e.Property(x => x.FormKey).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.FormKey).IsUnique();
        });

        b.Entity<FormFieldDefinition>(e =>
        {
            e.Property(x => x.FieldKey).HasMaxLength(100).IsRequired();
            e.Property(x => x.DataType).HasMaxLength(30).IsRequired();
            e.Property(x => x.ValidationKey).HasMaxLength(100);

            e.HasIndex(x => new { x.FormDefinitionId, x.FieldKey }).IsUnique();
        });

        b.Entity<FormFieldTranslation>(e =>
        {
            e.Property(x => x.Label).HasMaxLength(200).IsRequired();
            e.Property(x => x.Placeholder).HasMaxLength(300);
            e.Property(x => x.HelpText).HasMaxLength(500);
            e.HasIndex(x => new { x.FormFieldDefinitionId, x.LanguageId }).IsUnique();
        });

        b.Entity<Provider>(e =>
        {
            e.Property(x => x.ProviderKey).HasMaxLength(50).IsRequired();
            e.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();
            e.HasIndex(x => x.ProviderKey).IsUnique();
            e.HasIndex(x => x.ProviderType);
        });

        b.Entity<CompanyIntegration>(e =>
        {
            e.Property(x => x.IntegrationName).HasMaxLength(200).IsRequired();
            e.HasIndex(x => new { x.CompanyId, x.ProviderId, x.Environment }).IsUnique();
        });

        b.Entity<CompanyIntegrationSecret>(e =>
        {
            e.Property(x => x.SecretKey).HasMaxLength(100).IsRequired();
            e.Property(x => x.SecretValueEncrypted).IsRequired();
            e.HasIndex(x => new { x.CompanyIntegrationId, x.SecretKey }).IsUnique();
        });

        b.Entity<BankAccount>(e =>
        {
            e.Property(x => x.Iban).HasMaxLength(34).IsRequired();
            e.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
            e.HasIndex(x => new { x.CompanyId, x.Iban }).IsUnique();
        });

        b.Entity<BankTransaction>(e =>
        {
            e.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
            e.Property(x => x.Description).HasMaxLength(1000).IsRequired();
            e.Property(x => x.UniqueHash).HasMaxLength(64).IsRequired();

            e.HasIndex(x => x.UniqueHash).IsUnique();
            e.HasIndex(x => new { x.CompanyId, x.BankAccountId, x.TxDateUtc });
        });

        b.Entity<ChartOfAccount>(e =>
        {
            e.Property(x => x.AccountCode).HasMaxLength(50).IsRequired();
            e.Property(x => x.AccountName).HasMaxLength(200).IsRequired();
            e.HasIndex(x => new { x.CompanyId, x.AccountCode }).IsUnique();
        });

        b.Entity<PaymentLink>(e =>
        {
            e.Property(x => x.TokenHash).HasMaxLength(64).IsRequired();
            e.HasIndex(x => x.TokenHash).IsUnique();
            e.HasIndex(x => new { x.CompanyId, x.ExpiresAtUtc });
        });
    }

    private static void ApplySoftDeleteFilters(ModelBuilder b)
    {
        foreach (var entityType in b.Model.GetEntityTypes())
        {
            if (!typeof(AuditableEntity).IsAssignableFrom(entityType.ClrType))
                continue;

            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var prop = Expression.Property(parameter, nameof(AuditableEntity.IsDeleted));
            var body = Expression.Equal(prop, Expression.Constant(false));
            var lambda = Expression.Lambda(body, parameter);

            entityType.SetQueryFilter(lambda);
        }
    }
}
