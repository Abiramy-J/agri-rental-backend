using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.Machine;

public class MachineQuestion : BaseEntity
{
    public MachineQuestionId Id { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionTextTamil { get; set; } = string.Empty; // Tamil translation
    public MachineType? ApplicableMachineType { get; set; } // Null means applicable to all
    public bool IsRequired { get; set; } = false;
    public int DisplayOrder { get; set; } = 0;
    public string? AnswerType { get; set; } // text, number, boolean, select
    public string? PossibleAnswers { get; set; } // JSON array for select type

    // Navigation Property
    public virtual ICollection<MachineQuestionAnswer> Answers { get; set; } = new List<MachineQuestionAnswer>();
}
