using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Events.Booking;

public record BookingCompletedEvent(
    BookingId BookingId,
    UserId FarmerId,
    UserId OwnerId,
    decimal TotalAmount
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
