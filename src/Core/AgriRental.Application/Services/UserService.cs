using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.Entities.User;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using Mapster;

namespace AgriRental.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto?> GetByIdAsync(UserId id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        return user?.Adapt<UserDto>();
    }

    public async Task<UserDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
        return user?.Adapt<UserDto>();
    }

    public async Task<IEnumerable<UserDto>> GetByTypeAsync(UserType userType, CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetByTypeAsync(userType, cancellationToken);
        return users.Adapt<IEnumerable<UserDto>>();
    }

    public async Task<UserDto> CreateAsync(UserCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.EmailExistsAsync(dto.Email, cancellationToken))
            throw new InvalidOperationException("Email already exists");

        if (await _userRepository.PhoneExistsAsync(dto.PhoneNumber, cancellationToken))
            throw new InvalidOperationException("Phone number already exists");

        var user = new User
        {
            Id = UserId.New(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            UserType = dto.UserType,
            ProfileImageUrl = dto.ProfileImageUrl,
            PreferredLanguage = dto.PreferredLanguage ?? "ta",
            Address = dto.Address,
            District = dto.District,
            City = dto.City,
            GramaNiladhariDivision = dto.GramaNiladhariDivision
        };

        var createdUser = await _userRepository.AddAsync(user, cancellationToken);
        return createdUser.Adapt<UserDto>();
    }

    public async Task<UserDto> UpdateAsync(UserId id, UserUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("User not found");

        if (dto.FirstName != null) user.FirstName = dto.FirstName;
        if (dto.LastName != null) user.LastName = dto.LastName;
        if (dto.PhoneNumber != null) user.PhoneNumber = dto.PhoneNumber;
        if (dto.ProfileImageUrl != null) user.ProfileImageUrl = dto.ProfileImageUrl;
        if (dto.PreferredLanguage != null) user.PreferredLanguage = dto.PreferredLanguage;
        if (dto.Address != null) user.Address = dto.Address;
        if (dto.District != null) user.District = dto.District;
        if (dto.City != null) user.City = dto.City;
        if (dto.GramaNiladhariDivision != null) user.GramaNiladhariDivision = dto.GramaNiladhariDivision;

        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user, cancellationToken);
        return user.Adapt<UserDto>();
    }

    public async Task DeleteAsync(UserId id, CancellationToken cancellationToken = default)
    {
        await _userRepository.DeleteAsync(id, cancellationToken);
    }

    public async Task<bool> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
        if (user == null || string.IsNullOrEmpty(user.PasswordHash))
            return false;

        return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
    }

    public async Task UpdatePasswordAsync(UserId id, string newPassword, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("User not found");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user, cancellationToken);
    }
}
