using AgriRental.Domain.Entities.Machine;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriRental.Infrastructure.EntityConfigurations.Machine;

public class MachineAvailabilityConfiguration : IEntityTypeConfiguration<MachineAvailability>
{
    public void Configure(EntityTypeBuilder<MachineAvailability> builder)
    {
        builder.ToTable("MachineAvailabilities");

        builder.HasKey(ma => ma.Id);

        builder.Property(ma => ma.MachineId)
            .HasConversion(
                id => id.Value,
                value => new MachineId(value));

        builder.Property(ma => ma.Notes)
            .HasMaxLength(500);

        builder.HasIndex(ma => new { ma.MachineId, ma.Date });

        builder.HasQueryFilter(ma => !ma.IsDeleted);
    }
}
