using AgriRental.Application.Models.Dtos;
using AgriRental.Application.Models.Request;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Interfaces.IServices;

public interface IWorkerService
{
    Task<WorkerDto?> GetByIdAsync(WorkerId id, CancellationToken cancellationToken = default);
    Task<WorkerDto?> GetByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<WorkerDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<WorkerDto>> SearchAsync(WorkerSearchRequest request, CancellationToken cancellationToken = default);
    Task<IEnumerable<WorkerDto>> GetAvailableAsync(DateTime date, string? district = null, MachineType? skill = null, CancellationToken cancellationToken = default);
    Task<WorkerDto> CreateAsync(WorkerCreateDto dto, CancellationToken cancellationToken = default);
    Task<WorkerDto> UpdateAsync(WorkerId id, WorkerUpdateDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(WorkerId id, CancellationToken cancellationToken = default);
    Task<WorkerDto> VerifyAsync(WorkerId id, VerificationStatus status, CancellationToken cancellationToken = default);
    Task UpdateAvailabilityAsync(WorkerId id, IEnumerable<WorkerAvailabilityDto> availabilities, CancellationToken cancellationToken = default);
}
