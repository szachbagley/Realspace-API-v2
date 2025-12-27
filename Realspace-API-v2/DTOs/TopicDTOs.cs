using System.ComponentModel.DataAnnotations;

namespace Realspace_API_v2.DTOs;

// Request DTOs
public class CreateTopicRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string TopicDescription { get; set; } = string.Empty;
}

// Response DTOs
public class TopicResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TopicDescription { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; }
    public int? PostsCount { get; set; }
}

public class TopicSummary
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TopicDescription { get; set; } = string.Empty;
}
