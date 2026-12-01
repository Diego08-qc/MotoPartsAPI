
namespace MotoPartsAPI.DTOs.Requests;

public class PieceRequestResponseDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public List<RequestDetailResponseDto> Details { get; set; }
        = new();
}

public class RequestDetailResponseDto
{
    public int PieceId { get; set; }

    public string PieceName { get; set; } = string.Empty;

    public int Quantity { get; set; }
}
