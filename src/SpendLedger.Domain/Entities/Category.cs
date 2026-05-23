using SpendLedger.Domain.Common;
using SpendLedger.Domain.Enums;

namespace SpendLedger.Domain.Entities;

public sealed class Category : AuditableEntity
{
    public Guid? UserId { get; set; }
    public string Name { get; set; } = default!;
    public CategoryKind Kind { get; set; }
    public SpendingBucket Bucket { get; set; }
    public int SortOrder { get; set; }
    public bool IsSystem { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<SubCategory> SubCategories { get; set; } = [];
    public ICollection<Transaction> Transactions { get; set; } = [];
}
