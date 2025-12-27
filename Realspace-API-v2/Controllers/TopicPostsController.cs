using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Realspace_API_v2.Data;
using Realspace_API_v2.DTOs;
using Realspace_API_v2.Models;

namespace Realspace_API_v2.Controllers;

[ApiController]
[Route("api/topicposts")]
public class TopicPostsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TopicPostsController(ApplicationDbContext context)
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

    [HttpGet("{topicPostId:guid}")]
    public async Task<ActionResult<TopicPostResponse>> GetTopicPost(Guid topicPostId)
    {
        var currentUserId = GetCurrentUserId();

        var topicPost = await _context.TopicPosts
            .Include(tp => tp.Author)
            .Include(tp => tp.Topic)
            .Include(tp => tp.Comments)
            .Include(tp => tp.Likes)
            .FirstOrDefaultAsync(tp => tp.Id == topicPostId);

        if (topicPost == null)
        {
            return NotFound(new { message = "Topic post not found" });
        }

        return Ok(new TopicPostResponse
        {
            Id = topicPost.Id,
            Content = topicPost.Content,
            LikesCount = topicPost.LikesCount,
            CreatedAt = topicPost.CreatedAt,
            Author = new UserSummary
            {
                Id = topicPost.Author.Id,
                Username = topicPost.Author.Username,
                DisplayName = topicPost.Author.DisplayName,
                ProfileImageUrl = topicPost.Author.ProfileImageUrl
            },
            Topic = new TopicSummary
            {
                Id = topicPost.Topic.Id,
                Name = topicPost.Topic.Name,
                TopicDescription = topicPost.Topic.TopicDescription
            },
            IsLikedByCurrentUser = currentUserId.HasValue && topicPost.Likes.Any(l => l.UserId == currentUserId.Value),
            CommentsCount = topicPost.Comments.Count
        });
    }

    [HttpPut("{topicPostId:guid}")]
    [Authorize]
    public async Task<ActionResult<TopicPostResponse>> UpdateTopicPost(Guid topicPostId, [FromBody] UpdateTopicPostRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var topicPost = await _context.TopicPosts
            .Include(tp => tp.Author)
            .Include(tp => tp.Topic)
            .Include(tp => tp.Comments)
            .Include(tp => tp.Likes)
            .FirstOrDefaultAsync(tp => tp.Id == topicPostId);

        if (topicPost == null)
        {
            return NotFound(new { message = "Topic post not found" });
        }

        if (topicPost.AuthorId != currentUserId.Value)
        {
            return Forbid();
        }

        topicPost.Content = request.Content;
        await _context.SaveChangesAsync();

        return Ok(new TopicPostResponse
        {
            Id = topicPost.Id,
            Content = topicPost.Content,
            LikesCount = topicPost.LikesCount,
            CreatedAt = topicPost.CreatedAt,
            Author = new UserSummary
            {
                Id = topicPost.Author.Id,
                Username = topicPost.Author.Username,
                DisplayName = topicPost.Author.DisplayName,
                ProfileImageUrl = topicPost.Author.ProfileImageUrl
            },
            Topic = new TopicSummary
            {
                Id = topicPost.Topic.Id,
                Name = topicPost.Topic.Name,
                TopicDescription = topicPost.Topic.TopicDescription
            },
            IsLikedByCurrentUser = topicPost.Likes.Any(l => l.UserId == currentUserId.Value),
            CommentsCount = topicPost.Comments.Count
        });
    }

    [HttpDelete("{topicPostId:guid}")]
    [Authorize]
    public async Task<ActionResult> DeleteTopicPost(Guid topicPostId)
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

        if (topicPost.AuthorId != currentUserId.Value)
        {
            return Forbid();
        }

        _context.TopicPosts.Remove(topicPost);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{topicPostId:guid}/like")]
    [Authorize]
    public async Task<ActionResult<TopicPostResponse>> LikeTopicPost(Guid topicPostId)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var topicPost = await _context.TopicPosts
            .Include(tp => tp.Author)
            .Include(tp => tp.Topic)
            .Include(tp => tp.Comments)
            .Include(tp => tp.Likes)
            .FirstOrDefaultAsync(tp => tp.Id == topicPostId);

        if (topicPost == null)
        {
            return NotFound(new { message = "Topic post not found" });
        }

        var existingLike = await _context.TopicPostUserLikes
            .FirstOrDefaultAsync(l => l.TopicPostId == topicPostId && l.UserId == currentUserId.Value);

        if (existingLike != null)
        {
            return BadRequest(new { message = "Already liked this topic post" });
        }

        var like = new TopicPostUserLike
        {
            TopicPostId = topicPostId,
            UserId = currentUserId.Value
        };

        _context.TopicPostUserLikes.Add(like);
        topicPost.LikesCount++;
        await _context.SaveChangesAsync();

        return Ok(new TopicPostResponse
        {
            Id = topicPost.Id,
            Content = topicPost.Content,
            LikesCount = topicPost.LikesCount,
            CreatedAt = topicPost.CreatedAt,
            Author = new UserSummary
            {
                Id = topicPost.Author.Id,
                Username = topicPost.Author.Username,
                DisplayName = topicPost.Author.DisplayName,
                ProfileImageUrl = topicPost.Author.ProfileImageUrl
            },
            Topic = new TopicSummary
            {
                Id = topicPost.Topic.Id,
                Name = topicPost.Topic.Name,
                TopicDescription = topicPost.Topic.TopicDescription
            },
            IsLikedByCurrentUser = true,
            CommentsCount = topicPost.Comments.Count
        });
    }

    [HttpDelete("{topicPostId:guid}/like")]
    [Authorize]
    public async Task<ActionResult<TopicPostResponse>> UnlikeTopicPost(Guid topicPostId)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var topicPost = await _context.TopicPosts
            .Include(tp => tp.Author)
            .Include(tp => tp.Topic)
            .Include(tp => tp.Comments)
            .Include(tp => tp.Likes)
            .FirstOrDefaultAsync(tp => tp.Id == topicPostId);

        if (topicPost == null)
        {
            return NotFound(new { message = "Topic post not found" });
        }

        var existingLike = await _context.TopicPostUserLikes
            .FirstOrDefaultAsync(l => l.TopicPostId == topicPostId && l.UserId == currentUserId.Value);

        if (existingLike == null)
        {
            return BadRequest(new { message = "Not liked yet" });
        }

        _context.TopicPostUserLikes.Remove(existingLike);
        topicPost.LikesCount = Math.Max(0, topicPost.LikesCount - 1);
        await _context.SaveChangesAsync();

        return Ok(new TopicPostResponse
        {
            Id = topicPost.Id,
            Content = topicPost.Content,
            LikesCount = topicPost.LikesCount,
            CreatedAt = topicPost.CreatedAt,
            Author = new UserSummary
            {
                Id = topicPost.Author.Id,
                Username = topicPost.Author.Username,
                DisplayName = topicPost.Author.DisplayName,
                ProfileImageUrl = topicPost.Author.ProfileImageUrl
            },
            Topic = new TopicSummary
            {
                Id = topicPost.Topic.Id,
                Name = topicPost.Topic.Name,
                TopicDescription = topicPost.Topic.TopicDescription
            },
            IsLikedByCurrentUser = false,
            CommentsCount = topicPost.Comments.Count
        });
    }
}
