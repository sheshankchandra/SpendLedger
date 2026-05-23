using SpendLedger.Domain.Common;

namespace SpendLedger.Domain.Entities;

public sealed class SubCategory : AuditableEntity
{
    public Guid CategoryId { get; set; }
    public Guid? UserId { get; set; }
    public string Name { get; set; } = default!;
    public int SortOrder { get; set; }
    public bool IsSystem { get; set; }
    public bool IsActive { get; set; } = true;

    public Category Category { get; set; } = default!;
    public ICollection<Transaction> Transactions { get; set; } = [];
}
