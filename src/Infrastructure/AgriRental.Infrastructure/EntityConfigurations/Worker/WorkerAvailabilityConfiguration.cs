using AgriRental.Domain.Entities.Worker;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriRental.Infrastructure.EntityConfigurations.Worker;

public class WorkerAvailabilityConfiguration : IEntityTypeConfiguration<WorkerAvailability>
{
    public void Configure(EntityTypeBuilder<WorkerAvailability> builder)
    {
        builder.ToTable("WorkerAvailabilities");

        builder.HasKey(wa => wa.Id);

        builder.Property(wa => wa.WorkerId)
            .HasConversion(
                id => id.Value,
                value => new WorkerId(value));

        builder.Property(wa => wa.Date)
            .IsRequired();

        builder.Property(wa => wa.Notes)
            .HasMaxLength(500);

        builder.HasOne(wa => wa.Worker)
            .WithMany(w => w.Availabilities)
            .HasForeignKey(wa => wa.WorkerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(wa => new { wa.WorkerId, wa.Date });

        builder.HasQueryFilter(wa => !wa.IsDeleted);
    }
}
