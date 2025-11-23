using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriRental.Infrastructure.EntityConfigurations.Review;

public class ReviewConfiguration : IEntityTypeConfiguration<Domain.Entities.Review.Review>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Review.Review> builder)
    {
        builder.ToTable("Reviews");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasConversion(
                id => id.Value,
                value => new ReviewId(value));

        builder.Property(r => r.BookingId)
            .HasConversion(
                id => id.Value,
                value => new BookingId(value));

        builder.Property(r => r.ReviewerId)
            .HasConversion(
                id => id.Value,
                value => new UserId(value));

        builder.Property(r => r.MachineId)
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? new MachineId(value.Value) : null);

        builder.Property(r => r.WorkerId)
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? new WorkerId(value.Value) : null);

        builder.Property(r => r.MachineReviewText)
            .HasMaxLength(2000);

        builder.Property(r => r.WorkerReviewText)
            .HasMaxLength(2000);

        builder.Property(r => r.OwnerReviewText)
            .HasMaxLength(2000);

        builder.Property(r => r.OwnerResponse)
            .HasMaxLength(2000);

        builder.HasOne(r => r.Booking)
            .WithOne(b => b.Review)
            .HasForeignKey<Domain.Entities.Review.Review>(r => r.BookingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Machine)
            .WithMany(m => m.Reviews)
            .HasForeignKey(r => r.MachineId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(r => r.Worker)
            .WithMany(w => w.Reviews)
            .HasForeignKey(r => r.WorkerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(r => r.MachineId);
        builder.HasIndex(r => r.WorkerId);

        builder.HasQueryFilter(r => !r.IsDeleted);
    }
}
