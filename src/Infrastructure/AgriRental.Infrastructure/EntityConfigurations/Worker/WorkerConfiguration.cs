using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriRental.Infrastructure.EntityConfigurations.Worker;

public class WorkerConfiguration : IEntityTypeConfiguration<Domain.Entities.Worker.Worker>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Worker.Worker> builder)
    {
        builder.ToTable("Workers");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Id)
            .HasConversion(
                id => id.Value,
                value => new WorkerId(value));

        builder.Property(w => w.UserId)
            .HasConversion(
                id => id.Value,
                value => new UserId(value));

        builder.Property(w => w.Description)
            .HasMaxLength(2000);

        builder.Property(w => w.HourlyRate)
            .HasPrecision(18, 2);

        builder.Property(w => w.DailyRate)
            .HasPrecision(18, 2);

        builder.Property(w => w.MachineSkills)
            .HasMaxLength(1000);

        builder.Property(w => w.Location)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(w => w.District)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(w => w.City)
            .HasMaxLength(100);

        builder.Property(w => w.IdProofUrl)
            .HasMaxLength(500);

        builder.Property(w => w.CertificateUrl)
            .HasMaxLength(500);

        builder.Property(w => w.AverageRating)
            .HasPrecision(3, 2);

        builder.HasOne(w => w.User)
            .WithOne(u => u.WorkerProfile)
            .HasForeignKey<Domain.Entities.Worker.Worker>(w => w.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(w => w.Availabilities)
            .WithOne(a => a.Worker)
            .HasForeignKey(a => a.WorkerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(w => w.District);
        builder.HasIndex(w => w.Status);

        builder.HasQueryFilter(w => !w.IsDeleted);
    }
}
