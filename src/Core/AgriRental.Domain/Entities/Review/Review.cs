using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.Review;

public class Review : BaseEntity
{
    public ReviewId Id { get; set; }
    public BookingId BookingId { get; set; }
    public UserId ReviewerId { get; set; } // Farmer who wrote the review
    public MachineId? MachineId { get; set; }
    public WorkerId? WorkerId { get; set; }

    // Review Details
    public int MachineRating { get; set; } // 1-5
    public int? WorkerRating { get; set; } // 1-5
    public int? OwnerRating { get; set; } // 1-5 for machine owner service
    public string? MachineReviewText { get; set; }
    public string? WorkerReviewText { get; set; }
    public string? OwnerReviewText { get; set; }

    // Response
    public string? OwnerResponse { get; set; }
    public DateTime? OwnerResponseDate { get; set; }

    // Navigation Properties
    public virtual Booking.Booking Booking { get; set; } = null!;
    public virtual User.User Reviewer { get; set; } = null!;
    public virtual Machine.Machine? Machine { get; set; }
    public virtual Worker.Worker? Worker { get; set; }
}
