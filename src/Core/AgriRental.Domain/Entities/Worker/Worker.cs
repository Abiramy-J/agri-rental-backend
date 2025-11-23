using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.Worker;

public class Worker : BaseEntity
{
    public WorkerId Id { get; set; }
    public UserId UserId { get; set; }

    // Worker Details
    public string? Description { get; set; }
    public int YearsOfExperience { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal? DailyRate { get; set; }

    // Skills - JSON array of machine types they can operate
    public string? MachineSkills { get; set; }

    // Availability
    public WorkerStatus Status { get; set; } = WorkerStatus.Available;
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;

    // Location
    public string Location { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string? City { get; set; }

    // Verification Documents
    public string? IdProofUrl { get; set; }
    public string? CertificateUrl { get; set; }

    // Ratings
    public double AverageRating { get; set; } = 0;
    public int TotalReviews { get; set; } = 0;
    public int TotalJobsCompleted { get; set; } = 0;

    // Navigation Properties
    public virtual User.User User { get; set; } = null!;
    public virtual ICollection<Booking.Booking> Bookings { get; set; } = new List<Booking.Booking>();
    public virtual ICollection<WorkerAvailability> Availabilities { get; set; } = new List<WorkerAvailability>();
    public virtual ICollection<Review.Review> Reviews { get; set; } = new List<Review.Review>();
}
