using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Application.Models.Dtos;

public record UserDto(
    UserId Id,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    UserType UserType,
    string? ProfileImageUrl,
    string? PreferredLanguage,
    bool IsEmailVerified,
    bool IsPhoneVerified,
    bool IsActive,
    string? Address,
    string? District,
    string? City,
    string? GramaNiladhariDivision,
    DateTime CreatedAt
);

public record UserCreateDto(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Password,
    UserType UserType,
    string? ProfileImageUrl = null,
    string? PreferredLanguage = "ta",
    string? Address = null,
    string? District = null,
    string? City = null,
    string? GramaNiladhariDivision = null
);

public record UserUpdateDto(
    string? FirstName = null,
    string? LastName = null,
    string? PhoneNumber = null,
    string? ProfileImageUrl = null,
    string? PreferredLanguage = null,
    string? Address = null,
    string? District = null,
    string? City = null,
    string? GramaNiladhariDivision = null
);

public record LoginRequestDto(
    string Email,
    string Password
);

public record LoginResponseDto(
    UserDto User,
    string Token
);
