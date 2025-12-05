using AgriRental.Application.Models.Dtos;
using AgriRental.Application.Models.Request;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Interfaces.IServices;

public interface IMachineService
{
    Task<MachineDto?> GetByIdAsync(MachineId id, CancellationToken cancellationToken = default);
    Task<MachineDetailDto?> GetDetailByIdAsync(MachineId id, CancellationToken cancellationToken = default);
    Task<IEnumerable<MachineDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<MachineDto>> GetAllForAdminAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<MachineDto>> GetByOwnerAsync(UserId ownerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<MachineDto>> SearchAsync(MachineSearchRequest request, CancellationToken cancellationToken = default);
    Task<IEnumerable<MachineDto>> GetAvailableAsync(DateTime startDate, DateTime endDate, string? district = null, MachineType? type = null, CancellationToken cancellationToken = default);
    Task<MachineDto> CreateAsync(MachineCreateDto dto, UserId ownerId, CancellationToken cancellationToken = default);
    Task<MachineDto> UpdateAsync(MachineId id, MachineUpdateDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(MachineId id, CancellationToken cancellationToken = default);
    Task<MachineDto> VerifyAsync(MachineId id, VerificationStatus status, CancellationToken cancellationToken = default);
    Task UpdateAvailabilityAsync(MachineId id, IEnumerable<MachineAvailabilityDto> availabilities, CancellationToken cancellationToken = default);
    Task<IEnumerable<MachineQuestionDto>> GetQuestionsAsync(MachineType? type = null, CancellationToken cancellationToken = default);
}
