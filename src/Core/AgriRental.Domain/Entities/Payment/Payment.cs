using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.Payment;

public class Payment : BaseEntity
{
    public PaymentId Id { get; set; }
    public BookingId BookingId { get; set; }
    public UserId PayerId { get; set; } // Farmer
    public UserId PayeeId { get; set; } // Machine Owner

    // Payment Details
    public decimal Amount { get; set; }
    public decimal CommissionAmount { get; set; }
    public decimal NetAmountToOwner { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    // Online Payment Details
    public string? TransactionId { get; set; }
    public string? PaymentGateway { get; set; } // Stripe, PayHere
    public string? GatewayTransactionId { get; set; }
    public string? PaymentIntentId { get; set; }

    // Refund Details
    public decimal? RefundAmount { get; set; }
    public string? RefundReason { get; set; }
    public DateTime? RefundedAt { get; set; }

    // Timestamps
    public DateTime? PaidAt { get; set; }

    // Navigation Properties
    public virtual Booking.Booking Booking { get; set; } = null!;
    public virtual User.User Payer { get; set; } = null!;
    public virtual User.User Payee { get; set; } = null!;
}
