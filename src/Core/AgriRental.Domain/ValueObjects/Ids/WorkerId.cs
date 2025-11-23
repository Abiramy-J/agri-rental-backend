namespace AgriRental.Domain.ValueObjects.Ids;

public readonly record struct WorkerId(Guid Value)
{
    public static WorkerId New() => new(Guid.NewGuid());
    public static WorkerId Empty => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}
