
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MotoPartsAPI.DTOs.Pieces;
using MotoPartsAPI.Services.Interfaces;

namespace MotoPartsAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PiecesController : ControllerBase
{
    private readonly IPieceService _pieceService;

    public PiecesController(IPieceService pieceService)
    {
        _pieceService = pieceService;
    }

    // Consultar todas las piezas
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var pieces = await _pieceService.GetAllAsync(cancellationToken);
        return Ok(pieces);
    }

    // Consultar una pieza por ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var piece = await _pieceService.GetByIdAsync(
            id, cancellationToken);

        if (piece is null)
            return NotFound(new { message = "Refacción no encontrada." });

        return Ok(piece);
    }

    // Registrar una refacción
    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Create(
        [FromBody] CreatePieceDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var piece = await _pieceService.CreateAsync(
                request, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = piece.Id },
                piece
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Actualizar una refacción
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdatePieceDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var piece = await _pieceService.UpdateAsync(
                id, request, cancellationToken);

            if (piece is null)
                return NotFound(new { message = "Refacción no encontrada." });

            return Ok(piece);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Desactivar una refacción
    [HttpPatch("{id:int}/deactivate")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Deactivate(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _pieceService.DeactivateAsync(
            id, cancellationToken);

        if (!result)
            return NotFound(new { message = "Refacción no encontrada." });

        return Ok(new
        {
            message = "Refacción desactivada correctamente."
        });
    }
}
