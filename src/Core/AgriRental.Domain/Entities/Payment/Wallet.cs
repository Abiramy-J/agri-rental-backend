using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.Payment;

public class Wallet : BaseEntity
{
    public WalletId Id { get; set; }
    public UserId UserId { get; set; }
    public decimal Balance { get; set; } = 0;
    public decimal TotalEarnings { get; set; } = 0;
    public decimal TotalWithdrawals { get; set; } = 0;
    public decimal PendingBalance { get; set; } = 0;

    // Bank Details for Withdrawal
    public string? BankName { get; set; }
    public string? AccountNumber { get; set; }
    public string? AccountHolderName { get; set; }
    public string? BranchCode { get; set; }

    // Navigation Properties
    public virtual User.User User { get; set; } = null!;
    public virtual ICollection<WalletTransaction> Transactions { get; set; } = new List<WalletTransaction>();
}
