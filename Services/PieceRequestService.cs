
using Microsoft.EntityFrameworkCore;
using MotoPartsAPI.Data;
using MotoPartsAPI.DTOs.Requests;
using MotoPartsAPI.Enums;
using MotoPartsAPI.Models;
using MotoPartsAPI.Services.Interfaces;

namespace MotoPartsAPI.Services;

public class PieceRequestService : IPieceRequestService
{
    private readonly AppDbContext _context;

    public PieceRequestService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PieceRequestResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var requests = await _context.PieceRequests
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Details)
                .ThenInclude(d => d.Piece)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

        return requests.Select(MapToResponse).ToList();
    }

    public async Task<PieceRequestResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var request = await _context.PieceRequests
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Details)
                .ThenInclude(d => d.Piece)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        return request is null ? null : MapToResponse(request);
    }

    public async Task<PieceRequestResponseDto> CreateAsync(
        CreatePieceRequestDto request,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (request.Details is null || request.Details.Count == 0)
            throw new ArgumentException(
                "La solicitud debe contener al menos una pieza."
            );

        if (request.Details.Any(d => d.PieceId <= 0 || d.Quantity <= 0))
            throw new ArgumentException(
                "Las piezas y cantidades deben ser válidas."
            );

        var user = await _context.Users.FirstOrDefaultAsync(
            u => u.Id == userId && u.IsActive,
            cancellationToken
        );

        if (user is null || user.Role != UserRole.Administrator)
            throw new UnauthorizedAccessException(
                "Solo un administrador puede crear solicitudes."
            );

        var pieceIds = request.Details
            .Select(d => d.PieceId)
            .Distinct()
            .ToList();

        var activePieceIds = await _context.Pieces
            .Where(p => pieceIds.Contains(p.Id) && p.IsActive)
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);

        if (activePieceIds.Count != pieceIds.Count)
            throw new ArgumentException(
                "Una o más piezas no existen o están inactivas."
            );

        var pieceRequest = new PieceRequest
        {
            UserId = userId,
            Status = RequestStatus.PENDING,
            Notes = request.Notes?.Trim(),
            CreatedAt = DateTime.UtcNow,
            Details = request.Details.Select(detail =>
                new RequestDetail
                {
                    PieceId = detail.PieceId,
                    Quantity = detail.Quantity
                }
            ).ToList()
        };

        _context.PieceRequests.Add(pieceRequest);

        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(
            pieceRequest.Id,
            cancellationToken
        ) ?? throw new InvalidOperationException(
            "No fue posible recuperar la solicitud creada."
        );
    }

    public async Task<PieceRequestResponseDto?> UpdateStatusAsync(
        int id,
        UpdateRequestStatusDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.Status != RequestStatus.APPROVED &&
            request.Status != RequestStatus.REJECTED)
        {
            throw new ArgumentException(
                "El estado solo puede ser APPROVED o REJECTED."
            );
        }

        var pieceRequest = await _context.PieceRequests
            .Include(r => r.User)
            .Include(r => r.Details)
                .ThenInclude(d => d.Piece)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (pieceRequest is null)
            return null;

        if (pieceRequest.Status != RequestStatus.PENDING)
            throw new InvalidOperationException(
                "Solo se pueden revisar solicitudes pendientes."
            );

        pieceRequest.Status = request.Status;
        pieceRequest.ReviewedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return MapToResponse(pieceRequest);
    }

    private static PieceRequestResponseDto MapToResponse(
        PieceRequest request)
    {
        return new PieceRequestResponseDto
        {
            Id = request.Id,
            UserId = request.UserId,
            CreatedBy = request.User.FullName,
            Status = request.Status.ToString(),
            Notes = request.Notes,
            CreatedAt = request.CreatedAt,
            ReviewedAt = request.ReviewedAt,
            Details = request.Details.Select(detail =>
                new RequestDetailResponseDto
                {
                    PieceId = detail.PieceId,
                    PieceName = detail.Piece.Name,
                    Quantity = detail.Quantity
                }
            ).ToList()
        };
    }
}
