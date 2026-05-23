using SpendLedger.Domain.Common;

namespace SpendLedger.Domain.Entities;

public sealed class Income : AuditableEntity
{
    public Guid UserId { get; set; }
    public DateOnly ReceivedOn { get; set; }
    public decimal Amount { get; set; }
    public string SourceName { get; set; } = default!;
    public string? Notes { get; set; }
}
