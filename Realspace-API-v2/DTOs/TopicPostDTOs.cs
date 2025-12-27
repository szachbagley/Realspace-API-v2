using System.ComponentModel.DataAnnotations;

namespace Realspace_API_v2.DTOs;

// Request DTOs
public class CreateTopicPostRequest
{
    [Required]
    [MaxLength(2000)]
    public string Content { get; set; } = string.Empty;
}

public class UpdateTopicPostRequest
{
    [Required]
    [MaxLength(2000)]
    public string Content { get; set; } = string.Empty;
}

// Response DTOs
public class TopicPostResponse
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public int LikesCount { get; set; }
    public DateTime? CreatedAt { get; set; }
    public UserSummary Author { get; set; } = null!;
    public TopicSummary Topic { get; set; } = null!;
    public bool? IsLikedByCurrentUser { get; set; }
    public int? CommentsCount { get; set; }
}

public class TopicPostSummary
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public int LikesCount { get; set; }
    public DateTime? CreatedAt { get; set; }
    public UserSummary Author { get; set; } = null!;
}
