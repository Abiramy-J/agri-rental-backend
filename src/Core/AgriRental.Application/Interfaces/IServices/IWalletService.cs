using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Interfaces.IServices;

public interface IWalletService
{
    Task<WalletDto?> GetByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);
    Task<decimal> GetBalanceAsync(UserId userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<WalletTransactionDto>> GetTransactionsAsync(UserId userId, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default);
    Task<WalletDto> CreateWalletAsync(UserId userId, CancellationToken cancellationToken = default);
    Task CreditAsync(UserId userId, decimal amount, BookingId? bookingId, string description, CancellationToken cancellationToken = default);
    Task<WalletTransactionDto> RequestWithdrawalAsync(UserId userId, decimal amount, CancellationToken cancellationToken = default);
    Task<WalletDto> UpdateBankDetailsAsync(UserId userId, BankDetailsDto bankDetails, CancellationToken cancellationToken = default);
}
