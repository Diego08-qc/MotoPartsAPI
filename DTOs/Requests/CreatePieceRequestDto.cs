
namespace MotoPartsAPI.DTOs.Requests;

public class CreatePieceRequestDto
{
    public string? Notes { get; set; }

    public List<CreateRequestDetailDto> Details { get; set; }
        = new();
}

public class CreateRequestDetailDto
{
    public int PieceId { get; set; }

    public int Quantity { get; set; }
}
