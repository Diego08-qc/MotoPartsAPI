
using MotoPartsAPI.DTOs.Auth;

namespace MotoPartsAPI.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default
    );
}
