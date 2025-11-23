using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Domain.Entities.Payment;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using AgriRental.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AgriRental.Infrastructure.Repositories;

public class EFWalletRepository : IWalletRepository
{
    private readonly AgriRentalDbContext _context;

    public EFWalletRepository(AgriRentalDbContext context)
    {
        _context = context;
    }

    public async Task<Wallet?> GetByIdAsync(WalletId id, CancellationToken cancellationToken = default)
    {
        return await _context.Wallets
            .Include(w => w.Transactions.OrderByDescending(t => t.CreatedAt).Take(10))
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }

    public async Task<Wallet?> GetByUserIdAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        return await _context.Wallets
            .Include(w => w.Transactions.OrderByDescending(t => t.CreatedAt).Take(10))
            .FirstOrDefaultAsync(w => w.UserId == userId, cancellationToken);
    }

    public async Task<Wallet> AddAsync(Wallet wallet, CancellationToken cancellationToken = default)
    {
        await _context.Wallets.AddAsync(wallet, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return wallet;
    }

    public async Task UpdateAsync(Wallet wallet, CancellationToken cancellationToken = default)
    {
        _context.Wallets.Update(wallet);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<decimal> GetBalanceAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == userId, cancellationToken);
        return wallet?.Balance ?? 0;
    }

    public async Task CreditAsync(WalletId walletId, decimal amount, BookingId? bookingId, string description, CancellationToken cancellationToken = default)
    {
        var wallet = await _context.Wallets
            .Include(w => w.Transactions)
            .FirstOrDefaultAsync(w => w.Id == walletId, cancellationToken);

        if (wallet == null) return;

        wallet.Balance += amount;
        wallet.TotalEarnings += amount;

        var transaction = new WalletTransaction
        {
            Id = Guid.NewGuid(),
            WalletId = walletId,
            BookingId = bookingId,
            TransactionType = TransactionType.Credit,
            Amount = amount,
            BalanceAfter = wallet.Balance,
            Description = description,
            ReferenceNumber = $"CR{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}"
        };

        wallet.Transactions.Add(transaction);
        wallet.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DebitAsync(WalletId walletId, decimal amount, string description, CancellationToken cancellationToken = default)
    {
        var wallet = await _context.Wallets
            .Include(w => w.Transactions)
            .FirstOrDefaultAsync(w => w.Id == walletId, cancellationToken);

        if (wallet == null || wallet.Balance < amount) return;

        wallet.Balance -= amount;

        var transaction = new WalletTransaction
        {
            Id = Guid.NewGuid(),
            WalletId = walletId,
            TransactionType = TransactionType.Debit,
            Amount = amount,
            BalanceAfter = wallet.Balance,
            Description = description,
            ReferenceNumber = $"DB{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}"
        };

        wallet.Transactions.Add(transaction);
        wallet.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<WalletTransaction>> GetTransactionsAsync(WalletId walletId, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default)
    {
        var query = _context.WalletTransactions.Where(t => t.WalletId == walletId);

        if (fromDate.HasValue)
        {
            query = query.Where(t => t.CreatedAt >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(t => t.CreatedAt <= toDate.Value);
        }

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync(cancellationToken);
    }
}
