
using MotoPartsAPI.Enums;

namespace MotoPartsAPI.Models;

public class InventoryMovement
{
    public int Id { get; set; }

    public int PieceId { get; set; }

    public int UserId { get; set; }

    public MovementType MovementType { get; set; }

    public int Quantity { get; set; }

    public int PreviousStock { get; set; }

    public int NewStock { get; set; }

    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Piece Piece { get; set; } = null!;

    public User User { get; set; } = null!;
}
