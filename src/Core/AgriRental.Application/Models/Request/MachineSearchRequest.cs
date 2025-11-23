using AgriRental.Domain.Enums;

namespace AgriRental.Application.Models.Request;

public record MachineSearchRequest(
    string? SearchTerm = null,
    string? District = null,
    string? City = null,
    MachineType? MachineType = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    DateTime? AvailableFrom = null,
    DateTime? AvailableTo = null,
    bool? HasOperator = null,
    double? MinRating = null,
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    bool SortDescending = false
);
