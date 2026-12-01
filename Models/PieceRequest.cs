
using MotoPartsAPI.Enums;

namespace MotoPartsAPI.Models;

public class PieceRequest
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.PENDING;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReviewedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;

    public ICollection<RequestDetail> Details { get; set; }
        = new List<RequestDetail>();
}
