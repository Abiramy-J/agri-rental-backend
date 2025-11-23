using AgriRental.Domain.Entities.Booking;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Interfaces.IRepositories;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(BookingId id, CancellationToken cancellationToken = default);
    Task<Booking?> GetByIdWithDetailsAsync(BookingId id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Booking>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Booking>> GetByFarmerIdAsync(UserId farmerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Booking>> GetByMachineIdAsync(MachineId machineId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Booking>> GetByOwnerIdAsync(UserId ownerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Booking>> GetByWorkerIdAsync(WorkerId workerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Booking>> GetByStatusAsync(BookingStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<Booking>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<Booking> AddAsync(Booking booking, CancellationToken cancellationToken = default);
    Task UpdateAsync(Booking booking, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(BookingId id, BookingStatus status, CancellationToken cancellationToken = default);
    Task<bool> HasConflictAsync(MachineId machineId, DateTime startDate, DateTime endDate, BookingId? excludeBookingId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(BookingId id, CancellationToken cancellationToken = default);
}
