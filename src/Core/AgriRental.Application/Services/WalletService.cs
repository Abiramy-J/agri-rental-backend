using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.Entities.Payment;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using Mapster;

namespace AgriRental.Application.Services;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _walletRepository;

    public WalletService(IWalletRepository walletRepository)
    {
        _walletRepository = walletRepository;
    }

    public async Task<WalletDto?> GetByUserIdAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(userId, cancellationToken);
        return wallet?.Adapt<WalletDto>();
    }

    public async Task<decimal> GetBalanceAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        return await _walletRepository.GetBalanceAsync(userId, cancellationToken);
    }

    public async Task<IEnumerable<WalletTransactionDto>> GetTransactionsAsync(UserId userId, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(userId, cancellationToken);
        if (wallet == null) return Enumerable.Empty<WalletTransactionDto>();

        var transactions = await _walletRepository.GetTransactionsAsync(wallet.Id, fromDate, toDate, cancellationToken);
        return transactions.Adapt<IEnumerable<WalletTransactionDto>>();
    }

    public async Task<WalletDto> CreateWalletAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        var existingWallet = await _walletRepository.GetByUserIdAsync(userId, cancellationToken);
        if (existingWallet != null)
            throw new InvalidOperationException("User already has a wallet");

        var wallet = new Wallet
        {
            Id = WalletId.New(),
            UserId = userId,
            Balance = 0,
            TotalEarnings = 0,
            TotalWithdrawals = 0,
            PendingBalance = 0
        };

        await _walletRepository.AddAsync(wallet, cancellationToken);
        return wallet.Adapt<WalletDto>();
    }

    public async Task CreditAsync(UserId userId, decimal amount, BookingId? bookingId, string description, CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("Wallet not found");

        await _walletRepository.CreditAsync(wallet.Id, amount, bookingId, description, cancellationToken);
    }

    public async Task<WalletTransactionDto> RequestWithdrawalAsync(UserId userId, decimal amount, CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("Wallet not found");

        if (wallet.Balance < amount)
            throw new InvalidOperationException("Insufficient balance");

        if (string.IsNullOrEmpty(wallet.BankName) || string.IsNullOrEmpty(wallet.AccountNumber))
            throw new InvalidOperationException("Bank details not configured");

        var transaction = new WalletTransaction
        {
            Id = Guid.NewGuid(),
            WalletId = wallet.Id,
            TransactionType = TransactionType.Withdrawal,
            Amount = amount,
            BalanceAfter = wallet.Balance - amount,
            Description = "Withdrawal request",
            ReferenceNumber = $"WD{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}",
            WithdrawalStatus = "Pending"
        };

        wallet.Balance -= amount;
        wallet.PendingBalance += amount;
        wallet.Transactions.Add(transaction);
        wallet.UpdatedAt = DateTime.UtcNow;

        await _walletRepository.UpdateAsync(wallet, cancellationToken);

        return transaction.Adapt<WalletTransactionDto>();
    }

    public async Task<WalletDto> UpdateBankDetailsAsync(UserId userId, BankDetailsDto bankDetails, CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("Wallet not found");

        wallet.BankName = bankDetails.BankName;
        wallet.AccountNumber = bankDetails.AccountNumber;
        wallet.AccountHolderName = bankDetails.AccountHolderName;
        wallet.BranchCode = bankDetails.BranchCode;
        wallet.UpdatedAt = DateTime.UtcNow;

        await _walletRepository.UpdateAsync(wallet, cancellationToken);
        return wallet.Adapt<WalletDto>();
    }
}
