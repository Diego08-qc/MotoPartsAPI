
namespace MotoPartsAPI.Models;

public class RequestDetail
{
    public int Id { get; set; }

    public int RequestId { get; set; }

    public int PieceId { get; set; }

    public int Quantity { get; set; }

    // Navigation properties
    public PieceRequest Request { get; set; } = null!;

    public Piece Piece { get; set; } = null!;
}
