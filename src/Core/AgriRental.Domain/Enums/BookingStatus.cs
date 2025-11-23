namespace AgriRental.Domain.Enums;

public enum BookingStatus
{
    Pending = 1,
    Confirmed = 2,
    InProgress = 3,
    Completed = 4,
    CancelledByFarmer = 5,
    CancelledByOwner = 6,
    CancelledDueToWeather = 7,
    Rejected = 8
}
