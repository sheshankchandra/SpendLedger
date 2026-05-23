using SpendLedger.Domain.Common;
using SpendLedger.Domain.Enums;

namespace SpendLedger.Domain.Entities;

public sealed class CardPayment : AuditableEntity
{
    public Guid BillingCycleId { get; set; }
    public Guid CreditCardId { get; set; }
    public Guid UserId { get; set; }
    public DateOnly PaidOn { get; set; }
    public decimal Amount { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? SourceAccountName { get; set; }
    public PaymentStatus Status { get; set; }

    public BillingCycle BillingCycle { get; set; } = default!;
    public CreditCard CreditCard { get; set; } = default!;
}
