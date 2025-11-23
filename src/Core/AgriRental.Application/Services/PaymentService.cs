using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.Entities.Payment;
using AgriRental.Domain.Enums;
using AgriRental.Domain.Events.Payment;
using AgriRental.Domain.ValueObjects.Ids;
using Mapster;
using MediatR;

namespace AgriRental.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IMediator _mediator;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IBookingRepository bookingRepository,
        IWalletRepository walletRepository,
        IMediator mediator)
    {
        _paymentRepository = paymentRepository;
        _bookingRepository = bookingRepository;
        _walletRepository = walletRepository;
        _mediator = mediator;
    }

    public async Task<PaymentDto?> GetByIdAsync(PaymentId id, CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByIdAsync(id, cancellationToken);
        return payment?.Adapt<PaymentDto>();
    }

    public async Task<PaymentDto?> GetByBookingIdAsync(BookingId bookingId, CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByBookingIdAsync(bookingId, cancellationToken);
        return payment?.Adapt<PaymentDto>();
    }

    public async Task<IEnumerable<PaymentDto>> GetByPayerIdAsync(UserId payerId, CancellationToken cancellationToken = default)
    {
        var payments = await _paymentRepository.GetByPayerIdAsync(payerId, cancellationToken);
        return payments.Adapt<IEnumerable<PaymentDto>>();
    }

    public async Task<IEnumerable<PaymentDto>> GetByPayeeIdAsync(UserId payeeId, CancellationToken cancellationToken = default)
    {
        var payments = await _paymentRepository.GetByPayeeIdAsync(payeeId, cancellationToken);
        return payments.Adapt<IEnumerable<PaymentDto>>();
    }

    public async Task<PaymentDto> CreatePaymentAsync(PaymentCreateDto dto, CancellationToken cancellationToken = default)
    {
        var netAmount = dto.Amount - dto.CommissionAmount;

        var payment = new Payment
        {
            Id = PaymentId.New(),
            BookingId = dto.BookingId,
            PayerId = dto.PayerId,
            PayeeId = dto.PayeeId,
            Amount = dto.Amount,
            CommissionAmount = dto.CommissionAmount,
            NetAmountToOwner = netAmount,
            PaymentMethod = dto.PaymentMethod,
            Status = PaymentStatus.Pending,
            TransactionId = Guid.NewGuid().ToString("N")
        };

        await _paymentRepository.AddAsync(payment, cancellationToken);
        return payment.Adapt<PaymentDto>();
    }

    public async Task<PaymentDto> ProcessOnlinePaymentAsync(BookingId bookingId, string paymentIntentId, CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByBookingIdAsync(bookingId, cancellationToken)
            ?? throw new InvalidOperationException("Payment not found");

        payment.PaymentIntentId = paymentIntentId;
        payment.GatewayTransactionId = paymentIntentId;
        payment.PaymentGateway = "Stripe"; // Or PayHere based on configuration
        payment.Status = PaymentStatus.Completed;
        payment.PaidAt = DateTime.UtcNow;
        payment.UpdatedAt = DateTime.UtcNow;

        await _paymentRepository.UpdateAsync(payment, cancellationToken);

        // Credit owner's wallet
        var ownerWallet = await _walletRepository.GetByUserIdAsync(payment.PayeeId, cancellationToken);
        if (ownerWallet != null)
        {
            await _walletRepository.CreditAsync(
                ownerWallet.Id,
                payment.NetAmountToOwner,
                payment.BookingId,
                $"Payment for booking {payment.BookingId}",
                cancellationToken);
        }

        await _mediator.Publish(new PaymentCompletedEvent(
            payment.Id,
            payment.BookingId,
            payment.PayerId,
            payment.PayeeId,
            payment.Amount,
            payment.CommissionAmount), cancellationToken);

        return payment.Adapt<PaymentDto>();
    }

    public async Task<PaymentDto> ConfirmCashPaymentAsync(BookingId bookingId, CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByBookingIdAsync(bookingId, cancellationToken)
            ?? throw new InvalidOperationException("Payment not found");

        if (payment.PaymentMethod != PaymentMethod.CashOnDelivery)
            throw new InvalidOperationException("Payment is not a cash payment");

        payment.Status = PaymentStatus.Completed;
        payment.PaidAt = DateTime.UtcNow;
        payment.UpdatedAt = DateTime.UtcNow;

        await _paymentRepository.UpdateAsync(payment, cancellationToken);

        // Credit owner's wallet for cash payments (commission will be collected separately)
        var ownerWallet = await _walletRepository.GetByUserIdAsync(payment.PayeeId, cancellationToken);
        if (ownerWallet != null)
        {
            await _walletRepository.CreditAsync(
                ownerWallet.Id,
                payment.NetAmountToOwner,
                payment.BookingId,
                $"Cash payment for booking {payment.BookingId}",
                cancellationToken);
        }

        await _mediator.Publish(new PaymentCompletedEvent(
            payment.Id,
            payment.BookingId,
            payment.PayerId,
            payment.PayeeId,
            payment.Amount,
            payment.CommissionAmount), cancellationToken);

        return payment.Adapt<PaymentDto>();
    }

    public async Task<PaymentDto> RefundAsync(PaymentId id, decimal amount, string reason, CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Payment not found");

        if (payment.Status != PaymentStatus.Completed)
            throw new InvalidOperationException("Only completed payments can be refunded");

        if (amount > payment.Amount)
            throw new InvalidOperationException("Refund amount cannot exceed payment amount");

        payment.RefundAmount = amount;
        payment.RefundReason = reason;
        payment.RefundedAt = DateTime.UtcNow;
        payment.Status = amount == payment.Amount ? PaymentStatus.Refunded : PaymentStatus.PartialRefund;
        payment.UpdatedAt = DateTime.UtcNow;

        await _paymentRepository.UpdateAsync(payment, cancellationToken);

        await _mediator.Publish(new PaymentRefundedEvent(
            payment.Id,
            payment.BookingId,
            amount,
            reason), cancellationToken);

        return payment.Adapt<PaymentDto>();
    }

    public Task<string> CreatePaymentIntentAsync(BookingId bookingId, CancellationToken cancellationToken = default)
    {
        // This would integrate with Stripe/PayHere
        // For now, returning a mock payment intent ID
        return Task.FromResult($"pi_{Guid.NewGuid():N}");
    }
}
