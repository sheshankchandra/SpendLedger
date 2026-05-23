using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendLedger.Domain.Entities;

namespace SpendLedger.Infrastructure.Persistence.Configurations;

public sealed class BillingCycleConfiguration : IEntityTypeConfiguration<BillingCycle>
{
    public void Configure(EntityTypeBuilder<BillingCycle> builder)
    {
        builder.ToTable("BillingCycles");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.OpeningBalance).HasPrecision(18, 2);
        builder.Property(x => x.PurchaseAmount).HasPrecision(18, 2);
        builder.Property(x => x.CashbackEarned).HasPrecision(18, 2);
        builder.Property(x => x.TotalDue).HasPrecision(18, 2);
        builder.Property(x => x.MinimumDue).HasPrecision(18, 2);
        builder.Property(x => x.AmountPaid).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.CreditCardId, x.Year, x.Month }).IsUnique();

        builder.HasOne(x => x.CreditCard)
            .WithMany(x => x.BillingCycles)
            .HasForeignKey(x => x.CreditCardId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
