using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Models.Dtos;

public record ReviewDto(
    ReviewId Id,
    BookingId BookingId,
    UserId ReviewerId,
    string ReviewerName,
    MachineId? MachineId,
    string? MachineName,
    WorkerId? WorkerId,
    string? WorkerName,
    int MachineRating,
    int? WorkerRating,
    int? OwnerRating,
    string? MachineReviewText,
    string? WorkerReviewText,
    string? OwnerReviewText,
    string? OwnerResponse,
    DateTime? OwnerResponseDate,
    DateTime CreatedAt
);

public record ReviewCreateDto(
    BookingId BookingId,
    UserId ReviewerId,
    int MachineRating,
    int? WorkerRating,
    int? OwnerRating,
    string? MachineReviewText,
    string? WorkerReviewText,
    string? OwnerReviewText
);

public record ReviewUpdateDto(
    int? MachineRating = null,
    int? WorkerRating = null,
    int? OwnerRating = null,
    string? MachineReviewText = null,
    string? WorkerReviewText = null,
    string? OwnerReviewText = null
);
