
using Microsoft.EntityFrameworkCore;
using MotoPartsAPI.Data;
using MotoPartsAPI.DTOs.Inventory;
using MotoPartsAPI.Enums;
using MotoPartsAPI.Models;
using MotoPartsAPI.Services.Interfaces;

namespace MotoPartsAPI.Services;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _context;

    public InventoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryMovementResponseDto> CreateMovementAsync(
        CreateInventoryMovementDto request,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (request.Quantity <= 0)
            throw new ArgumentException(
                "La cantidad debe ser mayor que cero."
            );

        var piece = await _context.Pieces.FirstOrDefaultAsync(
            p => p.Id == request.PieceId && p.IsActive,
            cancellationToken
        );

        if (piece is null)
            throw new KeyNotFoundException(
                "La pieza no existe o está inactiva."
            );

        var userExists = await _context.Users.AnyAsync(
            u => u.Id == userId && u.IsActive,
            cancellationToken
        );

        if (!userExists)
            throw new UnauthorizedAccessException(
                "El usuario no existe o está inactivo."
            );

        var previousStock = piece.Stock;
        int newStock;

        switch (request.MovementType)
        {
            case MovementType.ENTRY:
                newStock = previousStock + request.Quantity;
                break;

            case MovementType.EXIT:
                if (previousStock < request.Quantity)
                    throw new InvalidOperationException(
                        "No hay existencias suficientes."
                    );

                newStock = previousStock - request.Quantity;
                break;

            case MovementType.ADJUSTMENT:
                newStock = request.Quantity;
                break;

            default:
                throw new ArgumentException(
                    "El tipo de movimiento no es válido."
                );
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken
            );

        try
        {
            piece.Stock = newStock;

            var movement = new InventoryMovement
            {
                PieceId = piece.Id,
                UserId = userId,
                MovementType = request.MovementType,
                Quantity = request.Quantity,
                PreviousStock = previousStock,
                NewStock = newStock,
                Reason = request.Reason?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.InventoryMovements.Add(movement);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return new InventoryMovementResponseDto
            {
                Id = movement.Id,
                PieceId = piece.Id,
                PieceName = piece.Name,
                UserId = userId,
                UserName = await _context.Users
                    .Where(u => u.Id == userId)
                    .Select(u => u.FullName)
                    .FirstAsync(cancellationToken),
                MovementType = movement.MovementType.ToString(),
                Quantity = movement.Quantity,
                PreviousStock = movement.PreviousStock,
                NewStock = movement.NewStock,
                Reason = movement.Reason,
                CreatedAt = movement.CreatedAt
            };
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<List<InventoryMovementResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.InventoryMovements
            .AsNoTracking()
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => new InventoryMovementResponseDto
            {
                Id = m.Id,
                PieceId = m.PieceId,
                PieceName = m.Piece.Name,
                UserId = m.UserId,
                UserName = m.User.FullName,
                MovementType = m.MovementType.ToString(),
                Quantity = m.Quantity,
                PreviousStock = m.PreviousStock,
                NewStock = m.NewStock,
                Reason = m.Reason,
                CreatedAt = m.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<List<InventoryMovementResponseDto>> GetByPieceIdAsync(
        int pieceId,
        CancellationToken cancellationToken = default)
    {
        return await _context.InventoryMovements
            .AsNoTracking()
            .Where(m => m.PieceId == pieceId)
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => new InventoryMovementResponseDto
            {
                Id = m.Id,
                PieceId = m.PieceId,
                PieceName = m.Piece.Name,
                UserId = m.UserId,
                UserName = m.User.FullName,
                MovementType = m.MovementType.ToString(),
                Quantity = m.Quantity,
                PreviousStock = m.PreviousStock,
                NewStock = m.NewStock,
                Reason = m.Reason,
                CreatedAt = m.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}
