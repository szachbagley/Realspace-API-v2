using System.ComponentModel.DataAnnotations;

namespace Realspace_API_v2.DTOs;

// Request DTOs
public class CreateCommentRequest
{
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;
}

// Response DTOs
public class CommentResponse
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; }
    public UserSummary Author { get; set; } = null!;
}
