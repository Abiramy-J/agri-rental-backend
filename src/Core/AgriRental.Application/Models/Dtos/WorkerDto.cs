using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Models.Dtos;

public record WorkerDto(
    WorkerId Id,
    UserId UserId,
    string Name,
    string? Description,
    int YearsOfExperience,
    decimal HourlyRate,
    decimal? DailyRate,
    IEnumerable<MachineType> MachineSkills,
    WorkerStatus Status,
    VerificationStatus VerificationStatus,
    string Location,
    string District,
    string? City,
    double AverageRating,
    int TotalReviews,
    int TotalJobsCompleted
);

public record WorkerCreateDto(
    UserId UserId,
    string? Description,
    int YearsOfExperience,
    decimal HourlyRate,
    decimal? DailyRate,
    IEnumerable<MachineType> MachineSkills,
    string Location,
    string District,
    string? City,
    string? IdProofUrl,
    string? CertificateUrl
);

public record WorkerUpdateDto(
    string? Description = null,
    int? YearsOfExperience = null,
    decimal? HourlyRate = null,
    decimal? DailyRate = null,
    IEnumerable<MachineType>? MachineSkills = null,
    string? Location = null,
    string? District = null,
    string? City = null,
    WorkerStatus? Status = null
);

public record WorkerAvailabilityDto(
    DateTime Date,
    TimeSpan? StartTime,
    TimeSpan? EndTime,
    bool IsAvailable,
    string? Notes
);
