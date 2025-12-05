using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Events.Booking;

public record BookingRejectedEvent(
    BookingId BookingId,
    UserId FarmerId,
    UserId OwnerId,
    string Reason
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
