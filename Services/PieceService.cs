
using Microsoft.EntityFrameworkCore;
using MotoPartsAPI.Data;
using MotoPartsAPI.DTOs.Pieces;
using MotoPartsAPI.Models;
using MotoPartsAPI.Services.Interfaces;

namespace MotoPartsAPI.Services;

public class PieceService : IPieceService
{
    private readonly AppDbContext _context;

    public PieceService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PieceResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Pieces
            .AsNoTracking()
            .Select(piece => MapToResponse(piece))
            .ToListAsync(cancellationToken);
    }

    public async Task<PieceResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var piece = await _context.Pieces
            .AsNoTracking()
            .FirstOrDefaultAsync(
                piece => piece.Id == id,
                cancellationToken
            );

        return piece is null ? null : MapToResponse(piece);
    }

    public async Task<PieceResponseDto> CreateAsync(
        CreatePieceDto request,
        CancellationToken cancellationToken = default)
    {
        ValidatePieceData(
            request.Code,
            request.Name,
            request.PurchasePrice,
            request.SalePrice,
            request.MinimumStock
        );

        var code = request.Code.Trim().ToUpperInvariant();

        bool codeExists = await _context.Pieces
            .AnyAsync(piece => piece.Code == code, cancellationToken);

        if (codeExists)
            throw new InvalidOperationException(
                "El código de la pieza ya está registrado."
            );

        var piece = new Piece
        {
            Code = code,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            PurchasePrice = request.PurchasePrice,
            SalePrice = request.SalePrice,
            Stock = 0,
            MinimumStock = request.MinimumStock,
            IsActive = true
        };

        _context.Pieces.Add(piece);

        await _context.SaveChangesAsync(cancellationToken);

        return MapToResponse(piece);
    }

    public async Task<PieceResponseDto?> UpdateAsync(
        int id,
        UpdatePieceDto request,
        CancellationToken cancellationToken = default)
    {
        var piece = await _context.Pieces
            .FirstOrDefaultAsync(
                piece => piece.Id == id,
                cancellationToken
            );

        if (piece is null)
            return null;

        ValidatePieceData(
            request.Code,
            request.Name,
            request.PurchasePrice,
            request.SalePrice,
            request.MinimumStock
        );

        var code = request.Code.Trim().ToUpperInvariant();

        bool codeExists = await _context.Pieces.AnyAsync(
            existing => existing.Code == code && existing.Id != id,
            cancellationToken
        );

        if (codeExists)
            throw new InvalidOperationException(
                "El código de la pieza ya está registrado."
            );

        piece.Code = code;
        piece.Name = request.Name.Trim();
        piece.Description = request.Description?.Trim();
        piece.PurchasePrice = request.PurchasePrice;
        piece.SalePrice = request.SalePrice;
        piece.MinimumStock = request.MinimumStock;

        await _context.SaveChangesAsync(cancellationToken);

        return MapToResponse(piece);
    }

    public async Task<bool> DeactivateAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var piece = await _context.Pieces
            .FirstOrDefaultAsync(
                piece => piece.Id == id,
                cancellationToken
            );

        if (piece is null)
            return false;

        piece.IsActive = false;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static void ValidatePieceData(
        string code,
        string name,
        decimal purchasePrice,
        decimal salePrice,
        int minimumStock)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("El código es obligatorio.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre es obligatorio.");

        if (purchasePrice < 0 || salePrice < 0)
            throw new ArgumentException(
                "Los precios no pueden ser negativos."
            );

        if (minimumStock < 0)
            throw new ArgumentException(
                "El stock mínimo no puede ser negativo."
            );
    }

    private static PieceResponseDto MapToResponse(Piece piece)
    {
        return new PieceResponseDto
        {
            Id = piece.Id,
            Code = piece.Code,
            Name = piece.Name,
            Description = piece.Description,
            PurchasePrice = piece.PurchasePrice,
            SalePrice = piece.SalePrice,
            Stock = piece.Stock,
            MinimumStock = piece.MinimumStock,
            IsActive = piece.IsActive,
            IsLowStock = piece.Stock <= piece.MinimumStock
        };
    }
}
