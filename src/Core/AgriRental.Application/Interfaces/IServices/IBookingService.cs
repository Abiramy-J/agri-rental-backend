using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Interfaces.IServices;

public interface IBookingService
{
    Task<BookingDto?> GetByIdAsync(BookingId id, CancellationToken cancellationToken = default);
    Task<BookingDetailDto?> GetDetailByIdAsync(BookingId id, CancellationToken cancellationToken = default);
    Task<IEnumerable<BookingDto>> GetByFarmerAsync(UserId farmerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<BookingDto>> GetByOwnerAsync(UserId ownerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<BookingDto>> GetByMachineAsync(MachineId machineId, CancellationToken cancellationToken = default);
    Task<IEnumerable<BookingDto>> GetByStatusAsync(BookingStatus status, CancellationToken cancellationToken = default);
    Task<BookingDto> CreateAsync(BookingCreateDto dto, CancellationToken cancellationToken = default);
    Task<BookingDto> ConfirmAsync(BookingId id, CancellationToken cancellationToken = default);
    Task<BookingDto> RejectAsync(BookingId id, string reason, CancellationToken cancellationToken = default);
    Task<BookingDto> CancelAsync(BookingId id, string reason, bool isWeatherCancellation = false, CancellationToken cancellationToken = default);
    Task<BookingDto> CompleteAsync(BookingId id, CancellationToken cancellationToken = default);
    Task<BookingDto> StartAsync(BookingId id, CancellationToken cancellationToken = default);
    Task<BookingPriceResultDto> CalculatePriceAsync(BookingPriceCalculationDto dto, CancellationToken cancellationToken = default);
    Task<bool> CheckAvailabilityAsync(MachineId machineId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}
