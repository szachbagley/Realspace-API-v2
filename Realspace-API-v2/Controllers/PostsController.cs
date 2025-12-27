using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Realspace_API_v2.Data;
using Realspace_API_v2.DTOs;
using Realspace_API_v2.Models;

namespace Realspace_API_v2.Controllers;

[ApiController]
[Route("api/posts")]
public class PostsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PostsController(ApplicationDbContext context)
    {
        _context = context;
    }

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim != null && Guid.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }
        return null;
    }

    [HttpGet]
    public async Task<ActionResult<List<PostResponse>>> GetPosts()
    {
        var currentUserId = GetCurrentUserId();

        var posts = await _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Comments)
            .Include(p => p.Likes)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var response = posts.Select(p => new PostResponse
        {
            Id = p.Id,
            Action = p.Action,
            Subject = p.Subject,
            Content = p.Content,
            ImageUrl = p.ImageUrl,
            LikesCount = p.LikesCount,
            CreatedAt = p.CreatedAt,
            Author = new UserSummary
            {
                Id = p.Author.Id,
                Username = p.Author.Username,
                DisplayName = p.Author.DisplayName,
                ProfileImageUrl = p.Author.ProfileImageUrl
            },
            IsLikedByCurrentUser = currentUserId.HasValue && p.Likes.Any(l => l.UserId == currentUserId.Value),
            CommentsCount = p.Comments.Count
        }).ToList();

        return Ok(response);
    }

    [HttpGet("{postId:guid}")]
    public async Task<ActionResult<PostResponse>> GetPost(Guid postId)
    {
        var currentUserId = GetCurrentUserId();

        var post = await _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Comments)
            .Include(p => p.Likes)
            .FirstOrDefaultAsync(p => p.Id == postId);

        if (post == null)
        {
            return NotFound(new { message = "Post not found" });
        }

        return Ok(new PostResponse
        {
            Id = post.Id,
            Action = post.Action,
            Subject = post.Subject,
            Content = post.Content,
            ImageUrl = post.ImageUrl,
            LikesCount = post.LikesCount,
            CreatedAt = post.CreatedAt,
            Author = new UserSummary
            {
                Id = post.Author.Id,
                Username = post.Author.Username,
                DisplayName = post.Author.DisplayName,
                ProfileImageUrl = post.Author.ProfileImageUrl
            },
            IsLikedByCurrentUser = currentUserId.HasValue && post.Likes.Any(l => l.UserId == currentUserId.Value),
            CommentsCount = post.Comments.Count
        });
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<PostResponse>> CreatePost([FromBody] CreatePostRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var user = await _context.Users.FindAsync(currentUserId.Value);
        if (user == null)
        {
            return Unauthorized();
        }

        var post = new Post
        {
            AuthorId = currentUserId.Value,
            Action = request.Action,
            Subject = request.Subject,
            Content = request.Content,
            ImageUrl = request.ImageUrl
        };

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        return Ok(new PostResponse
        {
            Id = post.Id,
            Action = post.Action,
            Subject = post.Subject,
            Content = post.Content,
            ImageUrl = post.ImageUrl,
            LikesCount = post.LikesCount,
            CreatedAt = post.CreatedAt,
            Author = new UserSummary
            {
                Id = user.Id,
                Username = user.Username,
                DisplayName = user.DisplayName,
                ProfileImageUrl = user.ProfileImageUrl
            },
            IsLikedByCurrentUser = false,
            CommentsCount = 0
        });
    }

    [HttpPut("{postId:guid}")]
    [Authorize]
    public async Task<ActionResult<PostResponse>> UpdatePost(Guid postId, [FromBody] UpdatePostRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var post = await _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Comments)
            .Include(p => p.Likes)
            .FirstOrDefaultAsync(p => p.Id == postId);

        if (post == null)
        {
            return NotFound(new { message = "Post not found" });
        }

        if (post.AuthorId != currentUserId.Value)
        {
            return Forbid();
        }

        if (request.Content != null)
        {
            post.Content = request.Content;
        }

        if (request.ImageUrl != null)
        {
            post.ImageUrl = request.ImageUrl;
        }

        await _context.SaveChangesAsync();

        return Ok(new PostResponse
        {
            Id = post.Id,
            Action = post.Action,
            Subject = post.Subject,
            Content = post.Content,
            ImageUrl = post.ImageUrl,
            LikesCount = post.LikesCount,
            CreatedAt = post.CreatedAt,
            Author = new UserSummary
            {
                Id = post.Author.Id,
                Username = post.Author.Username,
                DisplayName = post.Author.DisplayName,
                ProfileImageUrl = post.Author.ProfileImageUrl
            },
            IsLikedByCurrentUser = post.Likes.Any(l => l.UserId == currentUserId.Value),
            CommentsCount = post.Comments.Count
        });
    }

    [HttpDelete("{postId:guid}")]
    [Authorize]
    public async Task<ActionResult> DeletePost(Guid postId)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var post = await _context.Posts.FindAsync(postId);

        if (post == null)
        {
            return NotFound(new { message = "Post not found" });
        }

        if (post.AuthorId != currentUserId.Value)
        {
            return Forbid();
        }

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{postId:guid}/like")]
    [Authorize]
    public async Task<ActionResult<PostResponse>> LikePost(Guid postId)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var post = await _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Comments)
            .Include(p => p.Likes)
            .FirstOrDefaultAsync(p => p.Id == postId);

        if (post == null)
        {
            return NotFound(new { message = "Post not found" });
        }

        // Check if already liked
        var existingLike = await _context.PostUserLikes
            .FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == currentUserId.Value);

        if (existingLike != null)
        {
            return BadRequest(new { message = "Already liked this post" });
        }

        var like = new PostUserLike
        {
            PostId = postId,
            UserId = currentUserId.Value
        };

        _context.PostUserLikes.Add(like);
        post.LikesCount++;
        await _context.SaveChangesAsync();

        return Ok(new PostResponse
        {
            Id = post.Id,
            Action = post.Action,
            Subject = post.Subject,
            Content = post.Content,
            ImageUrl = post.ImageUrl,
            LikesCount = post.LikesCount,
            CreatedAt = post.CreatedAt,
            Author = new UserSummary
            {
                Id = post.Author.Id,
                Username = post.Author.Username,
                DisplayName = post.Author.DisplayName,
                ProfileImageUrl = post.Author.ProfileImageUrl
            },
            IsLikedByCurrentUser = true,
            CommentsCount = post.Comments.Count
        });
    }

    [HttpDelete("{postId:guid}/like")]
    [Authorize]
    public async Task<ActionResult<PostResponse>> UnlikePost(Guid postId)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var post = await _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Comments)
            .Include(p => p.Likes)
            .FirstOrDefaultAsync(p => p.Id == postId);

        if (post == null)
        {
            return NotFound(new { message = "Post not found" });
        }

        var existingLike = await _context.PostUserLikes
            .FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == currentUserId.Value);

        if (existingLike == null)
        {
            return BadRequest(new { message = "Not liked yet" });
        }

        _context.PostUserLikes.Remove(existingLike);
        post.LikesCount = Math.Max(0, post.LikesCount - 1);
        await _context.SaveChangesAsync();

        return Ok(new PostResponse
        {
            Id = post.Id,
            Action = post.Action,
            Subject = post.Subject,
            Content = post.Content,
            ImageUrl = post.ImageUrl,
            LikesCount = post.LikesCount,
            CreatedAt = post.CreatedAt,
            Author = new UserSummary
            {
                Id = post.Author.Id,
                Username = post.Author.Username,
                DisplayName = post.Author.DisplayName,
                ProfileImageUrl = post.Author.ProfileImageUrl
            },
            IsLikedByCurrentUser = false,
            CommentsCount = post.Comments.Count
        });
    }
}
