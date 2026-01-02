using System.ComponentModel.DataAnnotations;

namespace Realspace_API_v2.DTOs;

// Request DTOs
public class CreateListItemRequest
{
    [Required]
    [MaxLength(50)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Subject { get; set; } = string.Empty;

    public bool IsPublic { get; set; } = false;
}

// Response DTOs
public class ListItemResponse
{
    public Guid Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public DateTime? CreatedAt { get; set; }
}
