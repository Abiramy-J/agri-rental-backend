using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Events.Booking;

public record BookingCancelledEvent(
    BookingId BookingId,
    UserId FarmerId,
    UserId OwnerId,
    string Reason,
    bool IsWeatherCancellation
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
