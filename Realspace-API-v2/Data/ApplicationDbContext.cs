using Microsoft.EntityFrameworkCore;
using Realspace_API_v2.Models;

namespace Realspace_API_v2.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Post> Posts { get; set; } = null!;
    public DbSet<Topic> Topics { get; set; } = null!;
    public DbSet<TopicPost> TopicPosts { get; set; } = null!;
    public DbSet<Comment> Comments { get; set; } = null!;
    public DbSet<Entity> Entities { get; set; } = null!;
    public DbSet<Event> Events { get; set; } = null!;
    public DbSet<ListItem> ListItems { get; set; } = null!;
    public DbSet<PostUserLike> PostUserLikes { get; set; } = null!;
    public DbSet<TopicPostUserLike> TopicPostUserLikes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Post configuration
        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasOne(p => p.Author)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // TopicPost configuration
        modelBuilder.Entity<TopicPost>(entity =>
        {
            entity.HasOne(tp => tp.Topic)
                .WithMany(t => t.Posts)
                .HasForeignKey(tp => tp.TopicId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(tp => tp.Author)
                .WithMany(u => u.TopicPosts)
                .HasForeignKey(tp => tp.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Comment configuration
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasOne(c => c.Author)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.Post)
                .WithMany(p => p.Comments)
                .HasForeignKey(c => c.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.TopicPost)
                .WithMany(tp => tp.Comments)
                .HasForeignKey(c => c.TopicPostId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Event configuration
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasOne(e => e.Entity)
                .WithMany(en => en.Events)
                .HasForeignKey(e => e.EntityId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ListItem configuration
        modelBuilder.Entity<ListItem>(entity =>
        {
            entity.HasOne(li => li.User)
                .WithMany(u => u.ListItems)
                .HasForeignKey(li => li.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // PostUserLike configuration
        modelBuilder.Entity<PostUserLike>(entity =>
        {
            entity.HasOne(pul => pul.Post)
                .WithMany(p => p.Likes)
                .HasForeignKey(pul => pul.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(pul => pul.User)
                .WithMany(u => u.PostLikes)
                .HasForeignKey(pul => pul.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // TopicPostUserLike configuration
        modelBuilder.Entity<TopicPostUserLike>(entity =>
        {
            entity.HasOne(tpul => tpul.TopicPost)
                .WithMany(tp => tp.Likes)
                .HasForeignKey(tpul => tpul.TopicPostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(tpul => tpul.User)
                .WithMany(u => u.TopicPostLikes)
                .HasForeignKey(tpul => tpul.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
