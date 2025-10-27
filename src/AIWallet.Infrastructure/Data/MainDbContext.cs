using AIWallet.Core.Entities;
using AIWallet.Core.Entities.OpenId;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace AIWallet.Infrastructure.Data;

public class MainDbContext : IdentityDbContext<User, AppRole, long>
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<Budget> Budgets { get; set; }
    public DbSet<Income> Incomes { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<TransactionLog> TransactionLogs { get; set; }
    public DbSet<Tag> Tags { get; set; }  
    public DbSet<IncomeTag> IncomeTags { get; set; }
    public DbSet<ExpenseTag> ExpenseTags { get; set; }

    public MainDbContext(DbContextOptions<MainDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<IdentityRoleClaim<long>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserRole<long>>().ToTable("UserRoles");
        builder.Entity<IdentityUserLogin<long>>().ToTable("UserLogins");
        builder.Entity<IdentityUserClaim<long>>().ToTable("UserClaims");

        //builder.Entity<SmsCodeMessage>().ToTable("SmsCodeMessages");
        //builder.Entity<AliposSmsMessage>().ToTable("AliposSmsMessages");

        builder.Entity<OpenIdApplication>().ToTable("OpenIddictEntityFrameworkCoreApplications");
        builder.Entity<OpenIdAuthorization>().ToTable("OpenIddictEntityFrameworkCoreAuthorizations");
        builder.Entity<OpenIdScope>().ToTable("OpenIddictEntityFrameworkCoreScopes");
        builder.Entity<OpenIdToken>().ToTable("OpenIddictEntityFrameworkCoreTokens");

        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

    }
}