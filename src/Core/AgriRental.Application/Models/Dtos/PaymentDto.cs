using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Models.Dtos;

public record PaymentDto(
    PaymentId Id,
    BookingId BookingId,
    UserId PayerId,
    string PayerName,
    UserId PayeeId,
    string PayeeName,
    decimal Amount,
    decimal CommissionAmount,
    decimal NetAmountToOwner,
    PaymentMethod PaymentMethod,
    PaymentStatus Status,
    string? TransactionId,
    string? PaymentGateway,
    decimal? RefundAmount,
    string? RefundReason,
    DateTime? RefundedAt,
    DateTime? PaidAt,
    DateTime CreatedAt
);

public record PaymentCreateDto(
    BookingId BookingId,
    UserId PayerId,
    UserId PayeeId,
    decimal Amount,
    decimal CommissionAmount,
    PaymentMethod PaymentMethod
);
