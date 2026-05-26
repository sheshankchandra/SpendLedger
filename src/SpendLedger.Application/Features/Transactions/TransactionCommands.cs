using MediatR;

namespace SpendLedger.Application.Features.Transactions;

public sealed record CreateTransactionCommand(
    Guid UserId,
    CreateTransactionRequest Request) : IRequest<TransactionDto>;

public sealed record UpdateTransactionCommand(
    Guid UserId,
    Guid TransactionId,
    UpdateTransactionRequest Request) : IRequest<TransactionDto>;

public sealed record DeleteTransactionCommand(
    Guid UserId,
    Guid TransactionId) : IRequest<bool>;

public sealed record GetTransactionQuery(
    Guid UserId,
    Guid TransactionId) : IRequest<TransactionDto?>;

public sealed record GetTransactionsQuery(
    Guid UserId,
    TransactionListQuery Query) : IRequest<PagedResult<TransactionDto>>;
