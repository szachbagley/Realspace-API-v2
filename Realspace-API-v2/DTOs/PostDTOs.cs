using System.ComponentModel.DataAnnotations;

namespace Realspace_API_v2.DTOs;

// Request DTOs
public class CreatePostRequest
{
    [Required]
    [MaxLength(50)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Subject { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Content { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}

public class UpdatePostRequest
{
    [MaxLength(2000)]
    public string? Content { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}

// Response DTOs
public class PostResponse
{
    public Guid Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? ImageUrl { get; set; }
    public int LikesCount { get; set; }
    public DateTime? CreatedAt { get; set; }
    public UserSummary Author { get; set; } = null!;
    public bool? IsLikedByCurrentUser { get; set; }
    public int? CommentsCount { get; set; }
}

public class PostSummary
{
    public Guid Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public int LikesCount { get; set; }
    public DateTime? CreatedAt { get; set; }
    public UserSummary Author { get; set; } = null!;
}
