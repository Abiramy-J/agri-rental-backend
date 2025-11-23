namespace AgriRental.Domain.ValueObjects.Ids;

public readonly record struct WalletId(Guid Value)
{
    public static WalletId New() => new(Guid.NewGuid());
    public static WalletId Empty => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}
