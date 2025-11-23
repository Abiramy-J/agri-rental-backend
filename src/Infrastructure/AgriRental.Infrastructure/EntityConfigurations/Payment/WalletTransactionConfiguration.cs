using AgriRental.Domain.Entities.Payment;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriRental.Infrastructure.EntityConfigurations.Payment;

public class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
{
    public void Configure(EntityTypeBuilder<WalletTransaction> builder)
    {
        builder.ToTable("WalletTransactions");

        builder.HasKey(wt => wt.Id);

        builder.Property(wt => wt.WalletId)
            .HasConversion(
                id => id.Value,
                value => new WalletId(value));

        builder.Property(wt => wt.BookingId)
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? new BookingId(value.Value) : null);

        builder.Property(wt => wt.Amount)
            .HasPrecision(18, 2);

        builder.Property(wt => wt.BalanceAfter)
            .HasPrecision(18, 2);

        builder.Property(wt => wt.Description)
            .HasMaxLength(500);

        builder.Property(wt => wt.ReferenceNumber)
            .HasMaxLength(50);

        builder.Property(wt => wt.WithdrawalStatus)
            .HasMaxLength(20);

        builder.HasIndex(wt => wt.WalletId);
        builder.HasIndex(wt => wt.CreatedAt);

        builder.HasQueryFilter(wt => !wt.IsDeleted);
    }
}
