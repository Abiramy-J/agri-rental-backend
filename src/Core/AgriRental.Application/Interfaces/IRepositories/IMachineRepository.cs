using AgriRental.Domain.Entities.Machine;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Interfaces.IRepositories;

public interface IMachineRepository
{
    Task<Machine?> GetByIdAsync(MachineId id, CancellationToken cancellationToken = default);
    Task<Machine?> GetByIdWithDetailsAsync(MachineId id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Machine>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Machine>> GetAllForAdminAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Machine>> GetByOwnerIdAsync(UserId ownerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Machine>> GetByTypeAsync(MachineType type, CancellationToken cancellationToken = default);
    Task<IEnumerable<Machine>> GetByLocationAsync(string district, string? city = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Machine>> GetAvailableAsync(DateTime startDate, DateTime endDate, string? district = null, MachineType? type = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Machine>> SearchAsync(string? searchTerm, string? district, MachineType? type, decimal? minPrice, decimal? maxPrice, CancellationToken cancellationToken = default);
    Task<Machine> AddAsync(Machine machine, CancellationToken cancellationToken = default);
    Task UpdateAsync(Machine machine, CancellationToken cancellationToken = default);
    Task DeleteAsync(MachineId id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(MachineId id, CancellationToken cancellationToken = default);
    Task UpdateRatingAsync(MachineId id, double newRating, int totalReviews, CancellationToken cancellationToken = default);
}
