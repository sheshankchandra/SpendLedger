using SpendLedger.Domain.Common;
using SpendLedger.Domain.Enums;

namespace SpendLedger.Domain.Entities;

public sealed class BillingCycle : AuditableEntity
{
    public Guid CreditCardId { get; set; }
    public Guid UserId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public DateOnly PeriodStart { get; set; }
    public DateOnly PeriodEnd { get; set; }
    public DateOnly StatementDate { get; set; }
    public DateOnly DueDate { get; set; }
    public decimal OpeningBalance { get; set; }
    public decimal PurchaseAmount { get; set; }
    public decimal CashbackEarned { get; set; }
    public decimal TotalDue { get; set; }
    public decimal MinimumDue { get; set; }
    public decimal AmountPaid { get; set; }
    public BillingCycleStatus Status { get; set; }

    public CreditCard CreditCard { get; set; } = default!;
    public ICollection<CardPayment> Payments { get; set; } = [];
    public ICollection<Transaction> Transactions { get; set; } = [];
}
