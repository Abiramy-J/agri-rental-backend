using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriRental.Infrastructure.EntityConfigurations.Machine;

public class MachineConfiguration : IEntityTypeConfiguration<Domain.Entities.Machine.Machine>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Machine.Machine> builder)
    {
        builder.ToTable("Machines");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .HasConversion(
                id => id.Value,
                value => new MachineId(value));

        builder.Property(m => m.OwnerId)
            .HasConversion(
                id => id.Value,
                value => new UserId(value));

        builder.Property(m => m.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(m => m.Description)
            .HasMaxLength(2000);

        builder.Property(m => m.HourlyRate)
            .HasPrecision(18, 2);

        builder.Property(m => m.DailyRate)
            .HasPrecision(18, 2);

        builder.Property(m => m.PerAcreRate)
            .HasPrecision(18, 2);

        builder.Property(m => m.Location)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(m => m.District)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(m => m.City)
            .HasMaxLength(100);

        builder.Property(m => m.Brand)
            .HasMaxLength(100);

        builder.Property(m => m.Model)
            .HasMaxLength(100);

        builder.Property(m => m.Condition)
            .HasMaxLength(50);

        builder.Property(m => m.OperatorChargePerHour)
            .HasPrecision(18, 2);

        builder.Property(m => m.PrimaryImageUrl)
            .HasMaxLength(500);

        builder.Property(m => m.AverageRating)
            .HasPrecision(3, 2);

        builder.HasOne(m => m.Owner)
            .WithOne(u => u.OwnedMachine)
            .HasForeignKey<Domain.Entities.Machine.Machine>(m => m.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(m => m.Images)
            .WithOne(i => i.Machine)
            .HasForeignKey(i => i.MachineId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Availabilities)
            .WithOne(a => a.Machine)
            .HasForeignKey(a => a.MachineId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.QuestionAnswers)
            .WithOne(qa => qa.Machine)
            .HasForeignKey(qa => qa.MachineId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => m.District);
        builder.HasIndex(m => m.MachineType);
        builder.HasIndex(m => m.Status);

        builder.HasQueryFilter(m => !m.IsDeleted);
    }
}
