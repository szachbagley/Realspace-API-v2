using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Realspace_API_v2.Models;

[Table("comments")]
public class Comment
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [Column("author_id")]
    public Guid AuthorId { get; set; }

    [Column("post_id")]
    public Guid? PostId { get; set; }

    [Column("topic_post_id")]
    public Guid? TopicPostId { get; set; }

    [Required]
    [Column("content")]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("AuthorId")]
    public User Author { get; set; } = null!;

    [ForeignKey("PostId")]
    public Post? Post { get; set; }

    [ForeignKey("TopicPostId")]
    public TopicPost? TopicPost { get; set; }
}
