using AgriRental.Domain.Entities.Payment;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriRental.Infrastructure.EntityConfigurations.Payment;

public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.ToTable("Wallets");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Id)
            .HasConversion(
                id => id.Value,
                value => new WalletId(value));

        builder.Property(w => w.UserId)
            .HasConversion(
                id => id.Value,
                value => new UserId(value));

        builder.Property(w => w.Balance)
            .HasPrecision(18, 2);

        builder.Property(w => w.TotalEarnings)
            .HasPrecision(18, 2);

        builder.Property(w => w.TotalWithdrawals)
            .HasPrecision(18, 2);

        builder.Property(w => w.PendingBalance)
            .HasPrecision(18, 2);

        builder.Property(w => w.BankName)
            .HasMaxLength(100);

        builder.Property(w => w.AccountNumber)
            .HasMaxLength(50);

        builder.Property(w => w.AccountHolderName)
            .HasMaxLength(200);

        builder.Property(w => w.BranchCode)
            .HasMaxLength(20);

        builder.HasOne(w => w.User)
            .WithOne(u => u.Wallet)
            .HasForeignKey<Wallet>(w => w.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(w => w.Transactions)
            .WithOne(t => t.Wallet)
            .HasForeignKey(t => t.WalletId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(w => w.UserId)
            .IsUnique();

        builder.HasQueryFilter(w => !w.IsDeleted);
    }
}
