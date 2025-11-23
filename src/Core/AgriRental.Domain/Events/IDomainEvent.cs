using MediatR;

namespace AgriRental.Domain.Events;

public interface IDomainEvent : INotification
{
    DateTime OccurredOn { get; }
}
