using AgriRental.Domain.Entities.Machine;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriRental.Infrastructure.EntityConfigurations.Machine;

public class MachineQuestionConfiguration : IEntityTypeConfiguration<MachineQuestion>
{
    public void Configure(EntityTypeBuilder<MachineQuestion> builder)
    {
        builder.ToTable("MachineQuestions");

        builder.HasKey(mq => mq.Id);

        builder.Property(mq => mq.Id)
            .HasConversion(
                id => id.Value,
                value => new MachineQuestionId(value));

        builder.Property(mq => mq.QuestionText)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(mq => mq.QuestionTextTamil)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(mq => mq.AnswerType)
            .HasMaxLength(50);

        builder.Property(mq => mq.PossibleAnswers)
            .HasMaxLength(2000);

        builder.HasQueryFilter(mq => !mq.IsDeleted);
    }
}
