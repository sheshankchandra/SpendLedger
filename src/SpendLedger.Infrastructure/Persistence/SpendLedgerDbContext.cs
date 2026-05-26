using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SpendLedger.Application.Interfaces;
using SpendLedger.Domain.Entities;
using SpendLedger.Infrastructure.Identity;
using SpendLedger.Infrastructure.Persistence.Seeders;

namespace SpendLedger.Infrastructure.Persistence;

public sealed class SpendLedgerDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IApplicationDbContext
{
    public SpendLedgerDbContext(DbContextOptions<SpendLedgerDbContext> options) : base(options) { }

    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<SubCategory> SubCategories => Set<SubCategory>();
    public DbSet<Income> Incomes => Set<Income>();
    public DbSet<CreditCard> CreditCards => Set<CreditCard>();
    public DbSet<BillingCycle> BillingCycles => Set<BillingCycle>();
    public DbSet<CardPayment> CardPayments => Set<CardPayment>();
    public DbSet<MonthlyBudget> MonthlyBudgets => Set<MonthlyBudget>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SpendLedgerDbContext).Assembly);
        CategorySeeder.SeedCategories(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Domain.Common.AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedUtc = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedUtc = DateTime.UtcNow;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
