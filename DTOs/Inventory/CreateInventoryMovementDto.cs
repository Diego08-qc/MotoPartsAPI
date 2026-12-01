
using MotoPartsAPI.Enums;

namespace MotoPartsAPI.DTOs.Inventory;

public class CreateInventoryMovementDto
{
    public int PieceId { get; set; }

    public MovementType MovementType { get; set; }

    public int Quantity { get; set; }

    public string? Reason { get; set; }
}
