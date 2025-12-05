using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Models.Dtos;

public record BookingDto(
    BookingId Id,
    UserId FarmerId,
    string FarmerName,
    MachineId MachineId,
    string MachineName,
    MachineType MachineType,
    WorkerId? WorkerId,
    string? WorkerName,
    DateTime BookingDate,
    DateTime StartDate,
    DateTime EndDate,
    string ServiceLocation,
    decimal TotalAmount,
    BookingStatus Status,
    PaymentMethod PaymentMethod,
    bool IncludesWorker
);

public record BookingDetailDto(
    BookingId Id,
    UserId FarmerId,
    string FarmerName,
    string FarmerPhone,
    MachineId MachineId,
    string MachineName,
    MachineType MachineType,
    UserId OwnerId,
    string OwnerName,
    string OwnerPhone,
    WorkerId? WorkerId,
    string? WorkerName,
    string? WorkerPhone,
    DateTime BookingDate,
    DateTime StartDate,
    DateTime EndDate,
    TimeSpan? StartTime,
    TimeSpan? EndTime,
    int? EstimatedHours,
    decimal? LandAreaInAcres,
    string ServiceLocation,
    string? ServiceLocationDetails,
    double? Latitude,
    double? Longitude,
    decimal MachineCharge,
    decimal? WorkerCharge,
    decimal? TransportCharge,
    decimal SubTotal,
    decimal CommissionAmount,
    decimal CommissionPercentage,
    decimal TotalAmount,
    BookingStatus Status,
    PaymentMethod PaymentMethod,
    bool IncludesWorker,
    string? CancellationReason,
    DateTime? CancelledAt,
    bool IsWeatherCancellation,
    string? FarmerNotes,
    string? OwnerNotes,
    DateTime CreatedAt
);

public record BookingCreateDto(
    UserId FarmerId,
    MachineId MachineId,
    WorkerId? WorkerId,
    DateTime StartDate,
    DateTime EndDate,
    TimeSpan? StartTime,
    TimeSpan? EndTime,
    int? EstimatedHours,
    decimal? LandAreaInAcres,
    string ServiceLocation,
    string? ServiceLocationDetails,
    double? Latitude,
    double? Longitude,
    PaymentMethod PaymentMethod,
    bool IncludesWorker,
    string? FarmerNotes
);

public record BookingPriceCalculationDto(
    MachineId MachineId,
    WorkerId? WorkerId,
    DateTime StartDate,
    DateTime EndDate,
    int? EstimatedHours,
    decimal? LandAreaInAcres
);

public record BookingPriceResultDto(
    decimal MachineCharge,
    decimal WorkerCharge,
    decimal TransportCharge,
    decimal SubTotal,
    decimal CommissionAmount,
    decimal CommissionPercentage,
    decimal TotalAmount
);
