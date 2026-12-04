using MotoPartsAPI.DTOs.Inventory;

namespace MotoPartsAPI.Services.Interfaces;

public interface IInventoryService
{
    Task<InventoryMovementResponseDto> CreateMovementAsync(
        CreateInventoryMovementDto request,
        int userId,
        CancellationToken cancellationToken = default
    );

    Task<List<InventoryMovementResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<List<InventoryMovementResponseDto>> GetByPieceIdAsync(
        int pieceId,
        CancellationToken cancellationToken = default
    );
}