using SpendLedger.Domain.Common;

namespace SpendLedger.Domain.Entities;

public sealed class MonthlyBudget : AuditableEntity
{
    public Guid UserId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal NeedsBudget { get; set; }
    public decimal WantsBudget { get; set; }
    public decimal SavingsTarget { get; set; }
    public string? Notes { get; set; }
}
