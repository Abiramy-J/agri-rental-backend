using AgriRental.Domain.Entities.Machine;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriRental.Infrastructure.EntityConfigurations.Machine;

public class MachineImageConfiguration : IEntityTypeConfiguration<MachineImage>
{
    public void Configure(EntityTypeBuilder<MachineImage> builder)
    {
        builder.ToTable("MachineImages");

        builder.HasKey(mi => mi.Id);

        builder.Property(mi => mi.MachineId)
            .HasConversion(
                id => id.Value,
                value => new MachineId(value));

        builder.Property(mi => mi.ImageUrl)
            .HasMaxLength(500)
            .IsRequired();

        builder.HasQueryFilter(mi => !mi.IsDeleted);
    }
}
