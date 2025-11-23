namespace AgriRental.Domain.ValueObjects.Ids;

public readonly record struct MachineQuestionId(Guid Value)
{
    public static MachineQuestionId New() => new(Guid.NewGuid());
    public static MachineQuestionId Empty => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}
