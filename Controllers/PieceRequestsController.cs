
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MotoPartsAPI.DTOs.Requests;
using MotoPartsAPI.Services.Interfaces;

namespace MotoPartsAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator")]
public class PieceRequestsController : ControllerBase
{
    private readonly IPieceRequestService _requestService;

    public PieceRequestsController(IPieceRequestService requestService)
    {
        _requestService = requestService;
    }

    // Consultar todas las solicitudes
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var requests = await _requestService.GetAllAsync(
            cancellationToken);

        return Ok(requests);
    }

    // Consultar solicitud por ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var request = await _requestService.GetByIdAsync(
            id, cancellationToken);

        if (request is null)
            return NotFound(new
            {
                message = "Solicitud no encontrada."
            });

        return Ok(request);
    }

    // Crear solicitud
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePieceRequestDto request,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdValue, out int userId))
            return Unauthorized();

        try
        {
            var result = await _requestService.CreateAsync(
                request,
                userId,
                cancellationToken
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result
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

    // Aprobar o rechazar solicitud
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdateRequestStatusDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _requestService.UpdateStatusAsync(
                id,
                request,
                cancellationToken
            );

            if (result is null)
                return NotFound(new
                {
                    message = "Solicitud no encontrada."
                });

            return Ok(result);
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
