using SpendLedger.Domain.Enums;

namespace SpendLedger.Application.Features.Transactions;

public sealed record TransactionDto
{
    public Guid Id { get; init; }
    public TransactionType Type { get; init; }
    public DateOnly OccurredOn { get; init; }
    public decimal Amount { get; init; }
    public Guid CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public SpendingBucket Bucket { get; init; }
    public Guid? SubCategoryId { get; init; }
    public string? SubCategoryName { get; init; }
    public PaymentMethod PaymentMethod { get; init; }
    public Guid? CreditCardId { get; init; }
    public string? CreditCardName { get; init; }
    public string? MerchantName { get; init; }
    public string? Notes { get; init; }
    public TransactionSource Source { get; init; }
    public bool IsReconciled { get; init; }
    public DateTime CreatedUtc { get; init; }
    public DateTime? UpdatedUtc { get; init; }
}

public sealed record CreateTransactionRequest
{
    public TransactionType Type { get; init; }
    public DateOnly OccurredOn { get; init; }
    public decimal Amount { get; init; }
    public Guid CategoryId { get; init; }
    public Guid? SubCategoryId { get; init; }
    public PaymentMethod PaymentMethod { get; init; }
    public Guid? CreditCardId { get; init; }
    public string? MerchantName { get; init; }
    public string? Notes { get; init; }
}

public sealed record UpdateTransactionRequest
{
    public TransactionType Type { get; init; }
    public DateOnly OccurredOn { get; init; }
    public decimal Amount { get; init; }
    public Guid CategoryId { get; init; }
    public Guid? SubCategoryId { get; init; }
    public PaymentMethod PaymentMethod { get; init; }
    public Guid? CreditCardId { get; init; }
    public string? MerchantName { get; init; }
    public string? Notes { get; init; }
}

public sealed record TransactionListQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 50;
    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public Guid? CategoryId { get; init; }
    public TransactionType? Type { get; init; }
    public PaymentMethod? PaymentMethod { get; init; }
}

public sealed record PagedResult<T>
{
    public List<T> Items { get; init; } = [];
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
