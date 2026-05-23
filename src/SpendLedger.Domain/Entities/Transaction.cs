using SpendLedger.Domain.Common;
using SpendLedger.Domain.Enums;

namespace SpendLedger.Domain.Entities;

public sealed class Transaction : AuditableEntity
{
    public Guid UserId { get; set; }
    public TransactionType Type { get; set; }
    public DateOnly OccurredOn { get; set; }
    public decimal Amount { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? SubCategoryId { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public Guid? CreditCardId { get; set; }
    public Guid? BillingCycleId { get; set; }
    public string? MerchantName { get; set; }
    public string? Notes { get; set; }
    public string? ExternalReference { get; set; }
    public TransactionSource Source { get; set; }
    public bool IsReconciled { get; set; }

    public Category Category { get; set; } = default!;
    public SubCategory? SubCategory { get; set; }
    public CreditCard? CreditCard { get; set; }
    public BillingCycle? BillingCycle { get; set; }
}
