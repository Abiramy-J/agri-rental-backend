using AgriRental.Domain.Entities.Worker;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Interfaces.IRepositories;

public interface IWorkerRepository
{
    Task<Worker?> GetByIdAsync(WorkerId id, CancellationToken cancellationToken = default);
    Task<Worker?> GetByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Worker>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Worker>> GetByLocationAsync(string district, string? city = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Worker>> GetBySkillAsync(MachineType machineType, CancellationToken cancellationToken = default);
    Task<IEnumerable<Worker>> GetAvailableAsync(DateTime date, string? district = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Worker>> SearchAsync(string? district, MachineType? skill, decimal? maxRate, CancellationToken cancellationToken = default);
    Task<Worker> AddAsync(Worker worker, CancellationToken cancellationToken = default);
    Task UpdateAsync(Worker worker, CancellationToken cancellationToken = default);
    Task DeleteAsync(WorkerId id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(WorkerId id, CancellationToken cancellationToken = default);
    Task UpdateRatingAsync(WorkerId id, double newRating, int totalReviews, CancellationToken cancellationToken = default);
}
