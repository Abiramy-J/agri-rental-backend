namespace AgriRental.Domain.ValueObjects.Ids;

public readonly record struct MachineId(Guid Value)
{
    public static MachineId New() => new(Guid.NewGuid());
    public static MachineId Empty => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}
