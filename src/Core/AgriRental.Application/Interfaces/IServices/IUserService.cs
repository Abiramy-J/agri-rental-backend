using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Interfaces.IServices;

public interface IUserService
{
    Task<UserDto?> GetByIdAsync(UserId id, CancellationToken cancellationToken = default);
    Task<UserDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserDto>> GetByTypeAsync(UserType userType, CancellationToken cancellationToken = default);
    Task<UserDto> CreateAsync(UserCreateDto dto, CancellationToken cancellationToken = default);
    Task<UserDto> UpdateAsync(UserId id, UserUpdateDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(UserId id, CancellationToken cancellationToken = default);
    Task<bool> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken = default);
    Task UpdatePasswordAsync(UserId id, string newPassword, CancellationToken cancellationToken = default);
}
