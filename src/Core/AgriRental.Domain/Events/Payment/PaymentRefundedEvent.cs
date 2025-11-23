using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Events.Payment;

public record PaymentRefundedEvent(
    PaymentId PaymentId,
    BookingId BookingId,
    decimal RefundAmount,
    string Reason
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
