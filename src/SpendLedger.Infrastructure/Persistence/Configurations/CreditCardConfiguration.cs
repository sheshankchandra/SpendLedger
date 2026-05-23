using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendLedger.Domain.Entities;

namespace SpendLedger.Infrastructure.Persistence.Configurations;

public sealed class CreditCardConfiguration : IEntityTypeConfiguration<CreditCard>
{
    public void Configure(EntityTypeBuilder<CreditCard> builder)
    {
        builder.ToTable("CreditCards");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Issuer).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Last4).HasMaxLength(4).IsRequired();
        builder.Property(x => x.Network).HasMaxLength(50).IsRequired();
        builder.Property(x => x.AnnualFee).HasPrecision(18, 2);
        builder.Property(x => x.FeeWaiverSpendTarget).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.UserId, x.Name }).IsUnique();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
