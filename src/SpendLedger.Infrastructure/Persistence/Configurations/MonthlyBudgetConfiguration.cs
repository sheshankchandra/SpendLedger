using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendLedger.Domain.Entities;

namespace SpendLedger.Infrastructure.Persistence.Configurations;

public sealed class MonthlyBudgetConfiguration : IEntityTypeConfiguration<MonthlyBudget>
{
    public void Configure(EntityTypeBuilder<MonthlyBudget> builder)
    {
        builder.ToTable("MonthlyBudgets");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.NeedsBudget).HasPrecision(18, 2);
        builder.Property(x => x.WantsBudget).HasPrecision(18, 2);
        builder.Property(x => x.SavingsTarget).HasPrecision(18, 2);
        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.HasIndex(x => new { x.UserId, x.Year, x.Month }).IsUnique();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
