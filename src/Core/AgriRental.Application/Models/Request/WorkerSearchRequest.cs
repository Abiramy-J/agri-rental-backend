using AgriRental.Domain.Enums;

namespace AgriRental.Application.Models.Request;

public record WorkerSearchRequest(
    string? District = null,
    string? City = null,
    MachineType? Skill = null,
    decimal? MaxHourlyRate = null,
    int? MinExperience = null,
    double? MinRating = null,
    DateTime? AvailableOn = null,
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    bool SortDescending = false
);
