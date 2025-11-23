using AgriRental.Domain.Entities.Payment;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Interfaces.IRepositories;

public interface IWalletRepository
{
    Task<Wallet?> GetByIdAsync(WalletId id, CancellationToken cancellationToken = default);
    Task<Wallet?> GetByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);
    Task<Wallet> AddAsync(Wallet wallet, CancellationToken cancellationToken = default);
    Task UpdateAsync(Wallet wallet, CancellationToken cancellationToken = default);
    Task<decimal> GetBalanceAsync(UserId userId, CancellationToken cancellationToken = default);
    Task CreditAsync(WalletId walletId, decimal amount, BookingId? bookingId, string description, CancellationToken cancellationToken = default);
    Task DebitAsync(WalletId walletId, decimal amount, string description, CancellationToken cancellationToken = default);
    Task<IEnumerable<WalletTransaction>> GetTransactionsAsync(WalletId walletId, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default);
}
