using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Events.Booking;

public record BookingConfirmedEvent(
    BookingId BookingId,
    UserId FarmerId,
    UserId OwnerId
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
