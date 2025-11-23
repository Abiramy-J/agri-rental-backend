using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Events.Payment;

public record PaymentCompletedEvent(
    PaymentId PaymentId,
    BookingId BookingId,
    UserId PayerId,
    UserId PayeeId,
    decimal Amount,
    decimal CommissionAmount
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
