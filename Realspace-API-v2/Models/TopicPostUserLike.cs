using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Realspace_API_v2.Models;

[Table("topic_post_user_likes")]
[Index(nameof(TopicPostId), nameof(UserId), IsUnique = true)]
public class TopicPostUserLike
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [Column("topic_post_id")]
    public Guid TopicPostId { get; set; }

    [Required]
    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("TopicPostId")]
    public TopicPost TopicPost { get; set; } = null!;

    [ForeignKey("UserId")]
    public User User { get; set; } = null!;
}
