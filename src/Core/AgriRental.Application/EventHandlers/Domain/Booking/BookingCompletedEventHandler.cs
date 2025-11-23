using AgriRental.Domain.Events.Booking;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgriRental.Application.EventHandlers.Domain.Booking;

public class BookingCompletedEventHandler : INotificationHandler<BookingCompletedEvent>
{
    private readonly ILogger<BookingCompletedEventHandler> _logger;

    public BookingCompletedEventHandler(ILogger<BookingCompletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(BookingCompletedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Booking completed: {BookingId}, Total Amount: {TotalAmount}",
            notification.BookingId,
            notification.TotalAmount);

        // TODO: Send review request to farmer
        // TODO: Update owner statistics

        return Task.CompletedTask;
    }
}
