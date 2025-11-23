using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.Machine;

public class Machine : BaseEntity
{
    public MachineId Id { get; set; }
    public UserId OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public MachineType MachineType { get; set; }
    public MachineStatus Status { get; set; } = MachineStatus.Available;
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;

    // Pricing
    public decimal HourlyRate { get; set; }
    public decimal? DailyRate { get; set; }
    public decimal? PerAcreRate { get; set; }

    // Location
    public string Location { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string? City { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    // Machine Details (from Q&A based listing)
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int? YearOfManufacture { get; set; }
    public string? Condition { get; set; }
    public bool HasOperator { get; set; } = false;
    public decimal? OperatorChargePerHour { get; set; }

    // Images
    public string? PrimaryImageUrl { get; set; }

    // Ratings
    public double AverageRating { get; set; } = 0;
    public int TotalReviews { get; set; } = 0;

    // Navigation Properties
    public virtual User.User Owner { get; set; } = null!;
    public virtual ICollection<MachineImage> Images { get; set; } = new List<MachineImage>();
    public virtual ICollection<MachineAvailability> Availabilities { get; set; } = new List<MachineAvailability>();
    public virtual ICollection<MachineQuestionAnswer> QuestionAnswers { get; set; } = new List<MachineQuestionAnswer>();
    public virtual ICollection<Booking.Booking> Bookings { get; set; } = new List<Booking.Booking>();
    public virtual ICollection<Review.Review> Reviews { get; set; } = new List<Review.Review>();
}
