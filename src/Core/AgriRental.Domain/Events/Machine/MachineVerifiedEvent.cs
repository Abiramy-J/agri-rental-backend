using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Events.Machine;

public record MachineVerifiedEvent(
    MachineId MachineId,
    UserId OwnerId
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
