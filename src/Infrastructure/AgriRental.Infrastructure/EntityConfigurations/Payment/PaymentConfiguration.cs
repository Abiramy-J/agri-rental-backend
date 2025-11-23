using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriRental.Infrastructure.EntityConfigurations.Payment;

public class PaymentConfiguration : IEntityTypeConfiguration<Domain.Entities.Payment.Payment>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Payment.Payment> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasConversion(
                id => id.Value,
                value => new PaymentId(value));

        builder.Property(p => p.BookingId)
            .HasConversion(
                id => id.Value,
                value => new BookingId(value));

        builder.Property(p => p.PayerId)
            .HasConversion(
                id => id.Value,
                value => new UserId(value));

        builder.Property(p => p.PayeeId)
            .HasConversion(
                id => id.Value,
                value => new UserId(value));

        builder.Property(p => p.Amount)
            .HasPrecision(18, 2);

        builder.Property(p => p.CommissionAmount)
            .HasPrecision(18, 2);

        builder.Property(p => p.NetAmountToOwner)
            .HasPrecision(18, 2);

        builder.Property(p => p.RefundAmount)
            .HasPrecision(18, 2);

        builder.Property(p => p.TransactionId)
            .HasMaxLength(100);

        builder.Property(p => p.PaymentGateway)
            .HasMaxLength(50);

        builder.Property(p => p.GatewayTransactionId)
            .HasMaxLength(200);

        builder.Property(p => p.PaymentIntentId)
            .HasMaxLength(200);

        builder.Property(p => p.RefundReason)
            .HasMaxLength(500);

        builder.HasOne(p => p.Booking)
            .WithOne(b => b.Payment)
            .HasForeignKey<Domain.Entities.Payment.Payment>(p => p.BookingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Payer)
            .WithMany()
            .HasForeignKey(p => p.PayerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Payee)
            .WithMany()
            .HasForeignKey(p => p.PayeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.TransactionId);
        builder.HasIndex(p => p.Status);

        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}
