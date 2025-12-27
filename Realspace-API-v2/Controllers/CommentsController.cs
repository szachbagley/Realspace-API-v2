using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Realspace_API_v2.Data;
using Realspace_API_v2.DTOs;
using Realspace_API_v2.Models;

namespace Realspace_API_v2.Controllers;

[ApiController]
[Route("api")]
public class CommentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CommentsController(ApplicationDbContext context)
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

    // Get comments for a post
    [HttpGet("posts/{postId:guid}/comments")]
    public async Task<ActionResult<List<CommentResponse>>> GetPostComments(Guid postId)
    {
        var post = await _context.Posts.FindAsync(postId);
        if (post == null)
        {
            return NotFound(new { message = "Post not found" });
        }

        var comments = await _context.Comments
            .Where(c => c.PostId == postId)
            .Include(c => c.Author)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        var response = comments.Select(c => new CommentResponse
        {
            Id = c.Id,
            Content = c.Content,
            CreatedAt = c.CreatedAt,
            Author = new UserSummary
            {
                Id = c.Author.Id,
                Username = c.Author.Username,
                DisplayName = c.Author.DisplayName,
                ProfileImageUrl = c.Author.ProfileImageUrl
            }
        }).ToList();

        return Ok(response);
    }

    // Get comments for a topic post
    [HttpGet("topicposts/{topicPostId:guid}/comments")]
    public async Task<ActionResult<List<CommentResponse>>> GetTopicPostComments(Guid topicPostId)
    {
        var topicPost = await _context.TopicPosts.FindAsync(topicPostId);
        if (topicPost == null)
        {
            return NotFound(new { message = "Topic post not found" });
        }

        var comments = await _context.Comments
            .Where(c => c.TopicPostId == topicPostId)
            .Include(c => c.Author)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        var response = comments.Select(c => new CommentResponse
        {
            Id = c.Id,
            Content = c.Content,
            CreatedAt = c.CreatedAt,
            Author = new UserSummary
            {
                Id = c.Author.Id,
                Username = c.Author.Username,
                DisplayName = c.Author.DisplayName,
                ProfileImageUrl = c.Author.ProfileImageUrl
            }
        }).ToList();

        return Ok(response);
    }

    // Create comment on a post
    [HttpPost("posts/{postId:guid}/comments")]
    [Authorize]
    public async Task<ActionResult<CommentResponse>> CreatePostComment(Guid postId, [FromBody] CreateCommentRequest request)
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

        var user = await _context.Users.FindAsync(currentUserId.Value);
        if (user == null)
        {
            return Unauthorized();
        }

        var comment = new Comment
        {
            AuthorId = currentUserId.Value,
            PostId = postId,
            Content = request.Content
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok(new CommentResponse
        {
            Id = comment.Id,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            Author = new UserSummary
            {
                Id = user.Id,
                Username = user.Username,
                DisplayName = user.DisplayName,
                ProfileImageUrl = user.ProfileImageUrl
            }
        });
    }

    // Create comment on a topic post
    [HttpPost("topicposts/{topicPostId:guid}/comments")]
    [Authorize]
    public async Task<ActionResult<CommentResponse>> CreateTopicPostComment(Guid topicPostId, [FromBody] CreateCommentRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var topicPost = await _context.TopicPosts.FindAsync(topicPostId);
        if (topicPost == null)
        {
            return NotFound(new { message = "Topic post not found" });
        }

        var user = await _context.Users.FindAsync(currentUserId.Value);
        if (user == null)
        {
            return Unauthorized();
        }

        var comment = new Comment
        {
            AuthorId = currentUserId.Value,
            TopicPostId = topicPostId,
            Content = request.Content
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok(new CommentResponse
        {
            Id = comment.Id,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            Author = new UserSummary
            {
                Id = user.Id,
                Username = user.Username,
                DisplayName = user.DisplayName,
                ProfileImageUrl = user.ProfileImageUrl
            }
        });
    }

    // Delete comment
    [HttpDelete("comments/{commentId:guid}")]
    [Authorize]
    public async Task<ActionResult> DeleteComment(Guid commentId)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var comment = await _context.Comments.FindAsync(commentId);

        if (comment == null)
        {
            return NotFound(new { message = "Comment not found" });
        }

        if (comment.AuthorId != currentUserId.Value)
        {
            return Forbid();
        }

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
