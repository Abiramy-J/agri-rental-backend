using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Events.Machine;

public record MachineListedEvent(
    MachineId MachineId,
    UserId OwnerId,
    MachineType MachineType,
    string Location
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
