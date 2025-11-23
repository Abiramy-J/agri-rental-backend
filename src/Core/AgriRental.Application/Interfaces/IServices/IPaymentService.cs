using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Interfaces.IServices;

public interface IPaymentService
{
    Task<PaymentDto?> GetByIdAsync(PaymentId id, CancellationToken cancellationToken = default);
    Task<PaymentDto?> GetByBookingIdAsync(BookingId bookingId, CancellationToken cancellationToken = default);
    Task<IEnumerable<PaymentDto>> GetByPayerIdAsync(UserId payerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<PaymentDto>> GetByPayeeIdAsync(UserId payeeId, CancellationToken cancellationToken = default);
    Task<PaymentDto> CreatePaymentAsync(PaymentCreateDto dto, CancellationToken cancellationToken = default);
    Task<PaymentDto> ProcessOnlinePaymentAsync(BookingId bookingId, string paymentIntentId, CancellationToken cancellationToken = default);
    Task<PaymentDto> ConfirmCashPaymentAsync(BookingId bookingId, CancellationToken cancellationToken = default);
    Task<PaymentDto> RefundAsync(PaymentId id, decimal amount, string reason, CancellationToken cancellationToken = default);
    Task<string> CreatePaymentIntentAsync(BookingId bookingId, CancellationToken cancellationToken = default);
}
