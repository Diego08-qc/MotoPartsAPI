
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MotoPartsAPI.DTOs.Inventory;
using MotoPartsAPI.Services.Interfaces;

namespace MotoPartsAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    // Consultar todos los movimientos
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var movements = await _inventoryService.GetAllAsync(
            cancellationToken);

        return Ok(movements);
    }

    // Consultar movimientos de una refacción
    [HttpGet("piece/{pieceId:int}")]
    public async Task<IActionResult> GetByPieceId(
        int pieceId,
        CancellationToken cancellationToken)
    {
        var movements = await _inventoryService.GetByPieceIdAsync(
            pieceId, cancellationToken);

        return Ok(movements);
    }

    // Registrar entrada, salida o ajuste
    [HttpPost("movement")]
    public async Task<IActionResult> CreateMovement(
        [FromBody] CreateInventoryMovementDto request,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
        {
            return Unauthorized(new
            {
                message = "No se pudo identificar al usuario."
            });
        }

        try
        {
            var movement = await _inventoryService.CreateMovementAsync(
                request,
                userId,
                cancellationToken
            );

            return Ok(movement);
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
}
