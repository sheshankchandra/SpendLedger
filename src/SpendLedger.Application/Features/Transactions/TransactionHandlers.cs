using MediatR;
using Microsoft.EntityFrameworkCore;
using SpendLedger.Application.Interfaces;
using SpendLedger.Domain.Entities;
using SpendLedger.Domain.Enums;
using SpendLedger.Domain.Enums;

namespace SpendLedger.Application.Features.Transactions;

public sealed class CreateTransactionHandler : IRequestHandler<CreateTransactionCommand, TransactionDto>
{
    private readonly IApplicationDbContext _context;

    public CreateTransactionHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TransactionDto> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Type = request.Request.Type,
            OccurredOn = request.Request.OccurredOn,
            Amount = request.Request.Amount,
            CategoryId = request.Request.CategoryId,
            SubCategoryId = request.Request.SubCategoryId,
            PaymentMethod = request.Request.PaymentMethod,
            CreditCardId = request.Request.CreditCardId,
            MerchantName = request.Request.MerchantName,
            Notes = request.Request.Notes,
            Source = TransactionSource.Manual,
            IsReconciled = false,
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync(cancellationToken);

        // Reload with navigation properties
        var result = await _context.Transactions
            .Include(t => t.Category)
            .Include(t => t.SubCategory)
            .Include(t => t.CreditCard)
            .FirstAsync(t => t.Id == transaction.Id, cancellationToken);

        return MapToDto(result);
    }

    private static TransactionDto MapToDto(Transaction t) => new()
    {
        Id = t.Id,
        Type = t.Type,
        OccurredOn = t.OccurredOn,
        Amount = t.Amount,
        CategoryId = t.CategoryId,
        CategoryName = t.Category.Name,
        Bucket = t.Category.Bucket,
        SubCategoryId = t.SubCategoryId,
        SubCategoryName = t.SubCategory?.Name,
        PaymentMethod = t.PaymentMethod,
        CreditCardId = t.CreditCardId,
        CreditCardName = t.CreditCard?.Name,
        MerchantName = t.MerchantName,
        Notes = t.Notes,
        Source = t.Source,
        IsReconciled = t.IsReconciled,
        CreatedUtc = t.CreatedUtc,
        UpdatedUtc = t.UpdatedUtc,
    };
}

public sealed class UpdateTransactionHandler : IRequestHandler<UpdateTransactionCommand, TransactionDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateTransactionHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TransactionDto> Handle(UpdateTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == request.TransactionId && t.UserId == request.UserId, cancellationToken)
            ?? throw new KeyNotFoundException($"Transaction {request.TransactionId} not found");

        transaction.Type = request.Request.Type;
        transaction.OccurredOn = request.Request.OccurredOn;
        transaction.Amount = request.Request.Amount;
        transaction.CategoryId = request.Request.CategoryId;
        transaction.SubCategoryId = request.Request.SubCategoryId;
        transaction.PaymentMethod = request.Request.PaymentMethod;
        transaction.CreditCardId = request.Request.CreditCardId;
        transaction.MerchantName = request.Request.MerchantName;
        transaction.Notes = request.Request.Notes;

        await _context.SaveChangesAsync(cancellationToken);

        // Reload with navigation properties
        var result = await _context.Transactions
            .Include(t => t.Category)
            .Include(t => t.SubCategory)
            .Include(t => t.CreditCard)
            .FirstAsync(t => t.Id == transaction.Id, cancellationToken);

        return MapToDto(result);
    }

    private static TransactionDto MapToDto(Transaction t) => new()
    {
        Id = t.Id,
        Type = t.Type,
        OccurredOn = t.OccurredOn,
        Amount = t.Amount,
        CategoryId = t.CategoryId,
        CategoryName = t.Category.Name,
        Bucket = t.Category.Bucket,
        SubCategoryId = t.SubCategoryId,
        SubCategoryName = t.SubCategory?.Name,
        PaymentMethod = t.PaymentMethod,
        CreditCardId = t.CreditCardId,
        CreditCardName = t.CreditCard?.Name,
        MerchantName = t.MerchantName,
        Notes = t.Notes,
        Source = t.Source,
        IsReconciled = t.IsReconciled,
        CreatedUtc = t.CreatedUtc,
        UpdatedUtc = t.UpdatedUtc,
    };
}

public sealed class DeleteTransactionHandler : IRequestHandler<DeleteTransactionCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteTransactionHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == request.TransactionId && t.UserId == request.UserId, cancellationToken);

        if (transaction is null)
            return false;

        transaction.IsDeleted = true;
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}

public sealed class GetTransactionHandler : IRequestHandler<GetTransactionQuery, TransactionDto?>
{
    private readonly IApplicationDbContext _context;

    public GetTransactionHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TransactionDto?> Handle(GetTransactionQuery request, CancellationToken cancellationToken)
    {
        var transaction = await _context.Transactions
            .Include(t => t.Category)
            .Include(t => t.SubCategory)
            .Include(t => t.CreditCard)
            .FirstOrDefaultAsync(t => t.Id == request.TransactionId && t.UserId == request.UserId, cancellationToken);

        return transaction is null ? null : MapToDto(transaction);
    }

    private static TransactionDto MapToDto(Transaction t) => new()
    {
        Id = t.Id,
        Type = t.Type,
        OccurredOn = t.OccurredOn,
        Amount = t.Amount,
        CategoryId = t.CategoryId,
        CategoryName = t.Category.Name,
        Bucket = t.Category.Bucket,
        SubCategoryId = t.SubCategoryId,
        SubCategoryName = t.SubCategory?.Name,
        PaymentMethod = t.PaymentMethod,
        CreditCardId = t.CreditCardId,
        CreditCardName = t.CreditCard?.Name,
        MerchantName = t.MerchantName,
        Notes = t.Notes,
        Source = t.Source,
        IsReconciled = t.IsReconciled,
        CreatedUtc = t.CreatedUtc,
        UpdatedUtc = t.UpdatedUtc,
    };
}

public sealed class GetTransactionsHandler : IRequestHandler<GetTransactionsQuery, PagedResult<TransactionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetTransactionsHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<TransactionDto>> Handle(GetTransactionsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Transactions
            .Include(t => t.Category)
            .Include(t => t.SubCategory)
            .Include(t => t.CreditCard)
            .Where(t => t.UserId == request.UserId);

        // Apply filters
        if (request.Query.StartDate.HasValue)
            query = query.Where(t => t.OccurredOn >= request.Query.StartDate.Value);

        if (request.Query.EndDate.HasValue)
            query = query.Where(t => t.OccurredOn <= request.Query.EndDate.Value);

        if (request.Query.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == request.Query.CategoryId.Value);

        if (request.Query.Type.HasValue)
            query = query.Where(t => t.Type == request.Query.Type.Value);

        if (request.Query.PaymentMethod.HasValue)
            query = query.Where(t => t.PaymentMethod == request.Query.PaymentMethod.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        // Apply pagination with keyset (OccurredOn desc, Id desc)
        var items = await query
            .OrderByDescending(t => t.OccurredOn)
            .ThenByDescending(t => t.Id)
            .Skip((request.Query.PageNumber - 1) * request.Query.PageSize)
            .Take(request.Query.PageSize)
            .Select(t => MapToDto(t))
            .ToListAsync(cancellationToken);

        return new PagedResult<TransactionDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.Query.PageNumber,
            PageSize = request.Query.PageSize,
        };
    }

    private static TransactionDto MapToDto(Transaction t) => new()
    {
        Id = t.Id,
        Type = t.Type,
        OccurredOn = t.OccurredOn,
        Amount = t.Amount,
        CategoryId = t.CategoryId,
        CategoryName = t.Category.Name,
        Bucket = t.Category.Bucket,
        SubCategoryId = t.SubCategoryId,
        SubCategoryName = t.SubCategory?.Name,
        PaymentMethod = t.PaymentMethod,
        CreditCardId = t.CreditCardId,
        CreditCardName = t.CreditCard?.Name,
        MerchantName = t.MerchantName,
        Notes = t.Notes,
        Source = t.Source,
        IsReconciled = t.IsReconciled,
        CreatedUtc = t.CreatedUtc,
        UpdatedUtc = t.UpdatedUtc,
    };
}
