namespace SpendLedger.Domain.Enums;

public enum BillingCycleStatus
{
    Open = 1,
    StatementGenerated = 2,
    PartiallyPaid = 3,
    Paid = 4,
    Overdue = 5
}
