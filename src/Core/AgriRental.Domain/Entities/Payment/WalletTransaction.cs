using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.Payment;

public class WalletTransaction : BaseEntity
{
    public Guid Id { get; set; }
    public WalletId WalletId { get; set; }
    public BookingId? BookingId { get; set; }

    // Transaction Details
    public TransactionType TransactionType { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public string? Description { get; set; }
    public string? ReferenceNumber { get; set; }

    // Withdrawal Details
    public string? WithdrawalStatus { get; set; } // Pending, Completed, Failed
    public DateTime? ProcessedAt { get; set; }

    // Navigation Property
    public virtual Wallet Wallet { get; set; } = null!;
}
