using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.Machine;

public class MachineQuestionAnswer : BaseEntity
{
    public Guid Id { get; set; }
    public MachineId MachineId { get; set; }
    public MachineQuestionId QuestionId { get; set; }
    public string Answer { get; set; } = string.Empty;

    // Navigation Properties
    public virtual Machine Machine { get; set; } = null!;
    public virtual MachineQuestion Question { get; set; } = null!;
}
