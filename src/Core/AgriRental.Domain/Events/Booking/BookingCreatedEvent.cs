using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Events.Booking;

public record BookingCreatedEvent(
    BookingId BookingId,
    UserId FarmerId,
    MachineId MachineId,
    UserId OwnerId,
    DateTime StartDate,
    DateTime EndDate
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
