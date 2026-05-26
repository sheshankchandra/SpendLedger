using Microsoft.EntityFrameworkCore;
using SpendLedger.Domain.Entities;

namespace SpendLedger.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Category> Categories { get; }
    DbSet<SubCategory> SubCategories { get; }
    DbSet<Transaction> Transactions { get; }
    DbSet<Income> Incomes { get; }
    DbSet<CreditCard> CreditCards { get; }
    DbSet<BillingCycle> BillingCycles { get; }
    DbSet<CardPayment> CardPayments { get; }
    DbSet<MonthlyBudget> MonthlyBudgets { get; }
    DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
