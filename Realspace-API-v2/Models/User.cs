using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Realspace_API_v2.Models;

[Table("users")]
public class User
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [Column("username")]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [Column("email")]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Column("password_hash")]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [Column("display_name")]
    [MaxLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    [Column("bio")]
    [MaxLength(500)]
    public string Bio { get; set; } = string.Empty;

    [Column("profile_image_url")]
    [MaxLength(500)]
    public string? ProfileImageUrl { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<ListItem> ListItems { get; set; } = new List<ListItem>();
    public ICollection<PostUserLike> PostLikes { get; set; } = new List<PostUserLike>();
    public ICollection<TopicPostUserLike> TopicPostLikes { get; set; } = new List<TopicPostUserLike>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<TopicPost> TopicPosts { get; set; } = new List<TopicPost>();
}
