using AgriRental.Domain.Events.Booking;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgriRental.Application.EventHandlers.Domain.Booking;

public class BookingCreatedEventHandler : INotificationHandler<BookingCreatedEvent>
{
    private readonly ILogger<BookingCreatedEventHandler> _logger;

    public BookingCreatedEventHandler(ILogger<BookingCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(BookingCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Booking created: {BookingId} for Machine {MachineId} by Farmer {FarmerId}",
            notification.BookingId,
            notification.MachineId,
            notification.FarmerId);

        // TODO: Send notification to machine owner
        // TODO: Send confirmation email/SMS to farmer

        return Task.CompletedTask;
    }
}
