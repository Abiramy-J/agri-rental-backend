using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.Booking;

public class Booking : BaseEntity
{
    public BookingId Id { get; set; }
    public UserId FarmerId { get; set; }
    public MachineId MachineId { get; set; }
    public WorkerId? WorkerId { get; set; }

    // Booking Details
    public DateTime BookingDate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public int? EstimatedHours { get; set; }
    public decimal? LandAreaInAcres { get; set; }

    // Location
    public string ServiceLocation { get; set; } = string.Empty;
    public string? ServiceLocationDetails { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    // Pricing
    public decimal MachineCharge { get; set; }
    public decimal? WorkerCharge { get; set; }
    public decimal? TransportCharge { get; set; }
    public decimal SubTotal { get; set; }
    public decimal CommissionAmount { get; set; }
    public decimal CommissionPercentage { get; set; }
    public decimal TotalAmount { get; set; }

    // Status
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public PaymentMethod PaymentMethod { get; set; }
    public bool IncludesWorker { get; set; } = false;

    // Cancellation
    public string? CancellationReason { get; set; }
    public DateTime? CancelledAt { get; set; }
    public bool IsWeatherCancellation { get; set; } = false;

    // Notes
    public string? FarmerNotes { get; set; }
    public string? OwnerNotes { get; set; }

    // Navigation Properties
    public virtual User.User Farmer { get; set; } = null!;
    public virtual Machine.Machine Machine { get; set; } = null!;
    public virtual Worker.Worker? Worker { get; set; }
    public virtual Payment.Payment? Payment { get; set; }
    public virtual Review.Review? Review { get; set; }
}
