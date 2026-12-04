using MotoPartsAPI.DTOs.Requests;

namespace MotoPartsAPI.Services.Interfaces;

public interface IPieceRequestService
{
    Task<List<PieceRequestResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<PieceRequestResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default
    );

    Task<PieceRequestResponseDto> CreateAsync(
        CreatePieceRequestDto request,
        int userId,
        CancellationToken cancellationToken = default
    );

    Task<PieceRequestResponseDto?> UpdateStatusAsync(
        int id,
        UpdateRequestStatusDto request,
        CancellationToken cancellationToken = default
    );
}