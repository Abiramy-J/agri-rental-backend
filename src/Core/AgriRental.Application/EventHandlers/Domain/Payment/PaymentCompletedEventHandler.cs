using AgriRental.Domain.Events.Payment;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgriRental.Application.EventHandlers.Domain.Payment;

public class PaymentCompletedEventHandler : INotificationHandler<PaymentCompletedEvent>
{
    private readonly ILogger<PaymentCompletedEventHandler> _logger;

    public PaymentCompletedEventHandler(ILogger<PaymentCompletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(PaymentCompletedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Payment completed: {PaymentId}, Amount: {Amount}, Commission: {Commission}",
            notification.PaymentId,
            notification.Amount,
            notification.CommissionAmount);

        // TODO: Send payment confirmation to payer
        // TODO: Send payment received notification to payee

        return Task.CompletedTask;
    }
}
