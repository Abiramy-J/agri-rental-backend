using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Models.Dtos;

public record MachineDto(
    MachineId Id,
    UserId OwnerId,
    string OwnerName,
    string Name,
    string? Description,
    MachineType MachineType,
    MachineStatus Status,
    VerificationStatus VerificationStatus,
    decimal HourlyRate,
    decimal? DailyRate,
    decimal? PerAcreRate,
    string Location,
    string District,
    string? City,
    string? PrimaryImageUrl,
    double AverageRating,
    int TotalReviews,
    bool HasOperator,
    decimal? OperatorChargePerHour
);

public record MachineDetailDto(
    MachineId Id,
    UserId OwnerId,
    string OwnerName,
    string OwnerPhone,
    string Name,
    string? Description,
    MachineType MachineType,
    MachineStatus Status,
    VerificationStatus VerificationStatus,
    decimal HourlyRate,
    decimal? DailyRate,
    decimal? PerAcreRate,
    string Location,
    string District,
    string? City,
    double? Latitude,
    double? Longitude,
    string? Brand,
    string? Model,
    int? YearOfManufacture,
    string? Condition,
    bool HasOperator,
    decimal? OperatorChargePerHour,
    string? PrimaryImageUrl,
    double AverageRating,
    int TotalReviews,
    IEnumerable<MachineImageDto> Images,
    IEnumerable<MachineAvailabilityDto> Availabilities,
    IEnumerable<MachineQuestionAnswerDto> QuestionAnswers,
    DateTime CreatedAt
);

public record MachineImageDto(
    Guid Id,
    MachineId MachineId,
    string ImageUrl,
    bool IsPrimary,
    int DisplayOrder
);

public record MachineCreateDto(
    string Name,
    string? Description,
    MachineType MachineType,
    decimal HourlyRate,
    decimal? DailyRate,
    decimal? PerAcreRate,
    string Location,
    string District,
    string? City,
    double? Latitude,
    double? Longitude,
    string? Brand,
    string? Model,
    int? YearOfManufacture,
    string? Condition,
    bool HasOperator,
    decimal? OperatorChargePerHour,
    IEnumerable<string>? ImageUrls,
    IEnumerable<MachineQuestionAnswerCreateDto>? QuestionAnswers
);

public record MachineUpdateDto(
    string? Name = null,
    string? Description = null,
    decimal? HourlyRate = null,
    decimal? DailyRate = null,
    decimal? PerAcreRate = null,
    string? Location = null,
    string? District = null,
    string? City = null,
    double? Latitude = null,
    double? Longitude = null,
    string? Brand = null,
    string? Model = null,
    int? YearOfManufacture = null,
    string? Condition = null,
    bool? HasOperator = null,
    decimal? OperatorChargePerHour = null,
    MachineStatus? Status = null
);

public record MachineAvailabilityDto(
    DateTime Date,
    TimeSpan? StartTime,
    TimeSpan? EndTime,
    bool IsAvailable,
    string? Notes
);

public record MachineQuestionDto(
    MachineQuestionId Id,
    string QuestionText,
    string QuestionTextTamil,
    MachineType? ApplicableMachineType,
    bool IsRequired,
    int DisplayOrder,
    string? AnswerType,
    IEnumerable<string>? PossibleAnswers
);

public record MachineQuestionAnswerDto(
    MachineQuestionId QuestionId,
    string QuestionText,
    string Answer
);

public record MachineQuestionAnswerCreateDto(
    MachineQuestionId QuestionId,
    string Answer
);
