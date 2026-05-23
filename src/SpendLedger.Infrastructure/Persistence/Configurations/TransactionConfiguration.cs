using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendLedger.Domain.Entities;

namespace SpendLedger.Infrastructure.Persistence.Configurations;

public sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.MerchantName).HasMaxLength(200);
        builder.Property(x => x.Notes).HasMaxLength(1000);
        builder.Property(x => x.ExternalReference).HasMaxLength(100);

        builder.HasIndex(x => new { x.UserId, x.OccurredOn });
        builder.HasIndex(x => new { x.UserId, x.CategoryId, x.OccurredOn });
        builder.HasIndex(x => new { x.UserId, x.CreditCardId, x.OccurredOn })
            .HasFilter("\"CreditCardId\" IS NOT NULL");

        builder.HasOne(x => x.Category)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SubCategory)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.SubCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CreditCard)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.CreditCardId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.BillingCycle)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.BillingCycleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
