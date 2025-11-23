using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Models.Dtos;

public record WalletDto(
    WalletId Id,
    UserId UserId,
    decimal Balance,
    decimal TotalEarnings,
    decimal TotalWithdrawals,
    decimal PendingBalance,
    string? BankName,
    string? AccountNumber,
    string? AccountHolderName,
    string? BranchCode
);

public record WalletTransactionDto(
    Guid Id,
    WalletId WalletId,
    BookingId? BookingId,
    TransactionType TransactionType,
    decimal Amount,
    decimal BalanceAfter,
    string? Description,
    string? ReferenceNumber,
    string? WithdrawalStatus,
    DateTime? ProcessedAt,
    DateTime CreatedAt
);

public record BankDetailsDto(
    string BankName,
    string AccountNumber,
    string AccountHolderName,
    string? BranchCode
);
