using SpendLedger.Domain.Common;

namespace SpendLedger.Domain.Entities;

public sealed class CreditCard : AuditableEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = default!;
    public string Issuer { get; set; } = default!;
    public string Last4 { get; set; } = default!;
    public string Network { get; set; } = default!;
    public int StatementDay { get; set; }
    public int DueDay { get; set; }
    public decimal AnnualFee { get; set; }
    public decimal FeeWaiverSpendTarget { get; set; }
    public int AnnualLoungeVisitsAllowed { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<BillingCycle> BillingCycles { get; set; } = [];
    public ICollection<Transaction> Transactions { get; set; } = [];
}
