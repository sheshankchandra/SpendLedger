using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SpendLedger.Infrastructure.Persistence;

namespace SpendLedger.Infrastructure.Persistence;

/// <summary>
/// Design-time factory for EF Core migrations tooling.
/// Uses a placeholder connection string — no running DB required to create migrations.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<SpendLedgerDbContext>
{
    public SpendLedgerDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SpendLedgerDbContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Database=spendledger;Username=postgres;Password=postgres",
            npgsqlOptions => npgsqlOptions.MigrationsAssembly(typeof(SpendLedgerDbContext).Assembly.FullName));

        return new SpendLedgerDbContext(optionsBuilder.Options);
    }
}
