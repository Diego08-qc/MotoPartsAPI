
namespace MotoPartsAPI.Models;

public class Piece
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal SalePrice { get; set; }

    public int Stock { get; set; }

    public int MinimumStock { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<InventoryMovement> InventoryMovements { get; set; }
        = new List<InventoryMovement>();

    public ICollection<RequestDetail> RequestDetails { get; set; }
        = new List<RequestDetail>();
}

