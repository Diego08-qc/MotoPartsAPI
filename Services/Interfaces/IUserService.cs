
using MotoPartsAPI.DTOs.Users;

namespace MotoPartsAPI.Services.Interfaces;

public interface IUserService
{
    Task<List<UserResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<UserResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default
    );

    Task<UserResponseDto> CreateAsync(
        CreateUserDto request,
        CancellationToken cancellationToken = default
    );

    Task<UserResponseDto?> UpdateAsync(
        int id,
        UpdateUserDto request,
        CancellationToken cancellationToken = default
    );

    Task<bool> DeactivateAsync(
        int id,
        CancellationToken cancellationToken = default
    );
}
