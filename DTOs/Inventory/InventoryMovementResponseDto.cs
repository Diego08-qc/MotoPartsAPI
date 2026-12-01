
namespace MotoPartsAPI.DTOs.Inventory;

public class InventoryMovementResponseDto
{
    public int Id { get; set; }

    public int PieceId { get; set; }

    public string PieceName { get; set; } = string.Empty;

    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string MovementType { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public int PreviousStock { get; set; }

    public int NewStock { get; set; }

    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; }
}
