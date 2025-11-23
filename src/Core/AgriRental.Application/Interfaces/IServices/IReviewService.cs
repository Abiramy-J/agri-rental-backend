using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Interfaces.IServices;

public interface IReviewService
{
    Task<ReviewDto?> GetByIdAsync(ReviewId id, CancellationToken cancellationToken = default);
    Task<ReviewDto?> GetByBookingIdAsync(BookingId bookingId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReviewDto>> GetByMachineIdAsync(MachineId machineId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReviewDto>> GetByWorkerIdAsync(WorkerId workerId, CancellationToken cancellationToken = default);
    Task<ReviewDto> CreateAsync(ReviewCreateDto dto, CancellationToken cancellationToken = default);
    Task<ReviewDto> UpdateAsync(ReviewId id, ReviewUpdateDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(ReviewId id, CancellationToken cancellationToken = default);
    Task<ReviewDto> AddOwnerResponseAsync(ReviewId id, string response, CancellationToken cancellationToken = default);
}
