using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Realspace_API_v2.Models;

[Table("topic_posts")]
public class TopicPost
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [Column("topic_id")]
    public Guid TopicId { get; set; }

    [Required]
    [Column("author_id")]
    public Guid AuthorId { get; set; }

    [Required]
    [Column("content")]
    [MaxLength(2000)]
    public string Content { get; set; } = string.Empty;

    [Column("likes_count")]
    public int LikesCount { get; set; } = 0;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("TopicId")]
    public Topic Topic { get; set; } = null!;

    [ForeignKey("AuthorId")]
    public User Author { get; set; } = null!;

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<TopicPostUserLike> Likes { get; set; } = new List<TopicPostUserLike>();
}
