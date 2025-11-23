using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.User;

public class User : BaseEntity
{
    public UserId Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? PasswordHash { get; set; }
    public UserType UserType { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? PreferredLanguage { get; set; } = "ta"; // Tamil as default for Jaffna
    public bool IsEmailVerified { get; set; } = false;
    public bool IsPhoneVerified { get; set; } = false;
    public bool IsActive { get; set; } = true;

    // Address Information
    public string? Address { get; set; }
    public string? District { get; set; }
    public string? City { get; set; }
    public string? GramaNiladhariDivision { get; set; } // GN Division

    // Navigation Properties
    public virtual ICollection<Booking.Booking> BookingsAsFarmer { get; set; } = new List<Booking.Booking>();
    public virtual Machine.Machine? OwnedMachine { get; set; }
    public virtual Worker.Worker? WorkerProfile { get; set; }
    public virtual Payment.Wallet? Wallet { get; set; }
}
