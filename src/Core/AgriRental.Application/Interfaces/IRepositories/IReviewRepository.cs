using AgriRental.Domain.Entities.Review;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Interfaces.IRepositories;

public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(ReviewId id, CancellationToken cancellationToken = default);
    Task<Review?> GetByBookingIdAsync(BookingId bookingId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Review>> GetByMachineIdAsync(MachineId machineId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Review>> GetByWorkerIdAsync(WorkerId workerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Review>> GetByReviewerIdAsync(UserId reviewerId, CancellationToken cancellationToken = default);
    Task<Review> AddAsync(Review review, CancellationToken cancellationToken = default);
    Task UpdateAsync(Review review, CancellationToken cancellationToken = default);
    Task DeleteAsync(ReviewId id, CancellationToken cancellationToken = default);
    Task<double> GetAverageRatingForMachineAsync(MachineId machineId, CancellationToken cancellationToken = default);
    Task<double> GetAverageRatingForWorkerAsync(WorkerId workerId, CancellationToken cancellationToken = default);
    Task<int> GetReviewCountForMachineAsync(MachineId machineId, CancellationToken cancellationToken = default);
    Task<int> GetReviewCountForWorkerAsync(WorkerId workerId, CancellationToken cancellationToken = default);
}
