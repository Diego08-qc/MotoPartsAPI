using MotoPartsAPI.DTOs.Pieces;

namespace MotoPartsAPI.Services.Interfaces;

public interface IPieceService
{
    Task<List<PieceResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<PieceResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default
    );

    Task<PieceResponseDto> CreateAsync(
        CreatePieceDto request,
        CancellationToken cancellationToken = default
    );

    Task<PieceResponseDto?> UpdateAsync(
        int id,
        UpdatePieceDto request,
        CancellationToken cancellationToken = default
    );

    Task<bool> DeactivateAsync(
        int id,
        CancellationToken cancellationToken = default
    );
}