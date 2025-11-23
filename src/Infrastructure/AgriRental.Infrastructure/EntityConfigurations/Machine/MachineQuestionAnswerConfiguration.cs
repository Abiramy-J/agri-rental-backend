using AgriRental.Domain.Entities.Machine;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriRental.Infrastructure.EntityConfigurations.Machine;

public class MachineQuestionAnswerConfiguration : IEntityTypeConfiguration<MachineQuestionAnswer>
{
    public void Configure(EntityTypeBuilder<MachineQuestionAnswer> builder)
    {
        builder.ToTable("MachineQuestionAnswers");

        builder.HasKey(mqa => mqa.Id);

        builder.Property(mqa => mqa.MachineId)
            .HasConversion(
                id => id.Value,
                value => new MachineId(value));

        builder.Property(mqa => mqa.QuestionId)
            .HasConversion(
                id => id.Value,
                value => new MachineQuestionId(value));

        builder.Property(mqa => mqa.Answer)
            .HasMaxLength(2000)
            .IsRequired();

        builder.HasOne(mqa => mqa.Machine)
            .WithMany(m => m.QuestionAnswers)
            .HasForeignKey(mqa => mqa.MachineId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(mqa => mqa.Question)
            .WithMany()
            .HasForeignKey(mqa => mqa.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(mqa => !mqa.IsDeleted);
    }
}
