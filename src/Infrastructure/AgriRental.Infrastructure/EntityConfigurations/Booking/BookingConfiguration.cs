using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriRental.Infrastructure.EntityConfigurations.Booking;

public class BookingConfiguration : IEntityTypeConfiguration<Domain.Entities.Booking.Booking>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Booking.Booking> builder)
    {
        builder.ToTable("Bookings");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasConversion(
                id => id.Value,
                value => new BookingId(value));

        builder.Property(b => b.FarmerId)
            .HasConversion(
                id => id.Value,
                value => new UserId(value));

        builder.Property(b => b.MachineId)
            .HasConversion(
                id => id.Value,
                value => new MachineId(value));

        builder.Property(b => b.WorkerId)
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? new WorkerId(value.Value) : null);

        builder.Property(b => b.ServiceLocation)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(b => b.ServiceLocationDetails)
            .HasMaxLength(1000);

        builder.Property(b => b.MachineCharge)
            .HasPrecision(18, 2);

        builder.Property(b => b.WorkerCharge)
            .HasPrecision(18, 2);

        builder.Property(b => b.TransportCharge)
            .HasPrecision(18, 2);

        builder.Property(b => b.SubTotal)
            .HasPrecision(18, 2);

        builder.Property(b => b.CommissionAmount)
            .HasPrecision(18, 2);

        builder.Property(b => b.CommissionPercentage)
            .HasPrecision(5, 2);

        builder.Property(b => b.TotalAmount)
            .HasPrecision(18, 2);

        builder.Property(b => b.LandAreaInAcres)
            .HasPrecision(10, 2);

        builder.Property(b => b.CancellationReason)
            .HasMaxLength(1000);

        builder.Property(b => b.FarmerNotes)
            .HasMaxLength(1000);

        builder.Property(b => b.OwnerNotes)
            .HasMaxLength(1000);

        builder.HasOne(b => b.Farmer)
            .WithMany(u => u.BookingsAsFarmer)
            .HasForeignKey(b => b.FarmerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Machine)
            .WithMany(m => m.Bookings)
            .HasForeignKey(b => b.MachineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Worker)
            .WithMany(w => w.Bookings)
            .HasForeignKey(b => b.WorkerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(b => b.FarmerId);
        builder.HasIndex(b => b.MachineId);
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => new { b.StartDate, b.EndDate });

        builder.HasQueryFilter(b => !b.IsDeleted);
    }
}
