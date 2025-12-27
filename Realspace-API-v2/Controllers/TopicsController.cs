using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Realspace_API_v2.Data;
using Realspace_API_v2.DTOs;
using Realspace_API_v2.Models;

namespace Realspace_API_v2.Controllers;

[ApiController]
[Route("api/topics")]
public class TopicsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TopicsController(ApplicationDbContext context)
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
    public async Task<ActionResult<List<TopicResponse>>> GetTopics()
    {
        var topics = await _context.Topics
            .Include(t => t.Posts)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        var response = topics.Select(t => new TopicResponse
        {
            Id = t.Id,
            Name = t.Name,
            TopicDescription = t.TopicDescription,
            CreatedAt = t.CreatedAt,
            PostsCount = t.Posts.Count
        }).ToList();

        return Ok(response);
    }

    [HttpGet("{topicId:guid}")]
    public async Task<ActionResult<TopicResponse>> GetTopic(Guid topicId)
    {
        var topic = await _context.Topics
            .Include(t => t.Posts)
            .FirstOrDefaultAsync(t => t.Id == topicId);

        if (topic == null)
        {
            return NotFound(new { message = "Topic not found" });
        }

        return Ok(new TopicResponse
        {
            Id = topic.Id,
            Name = topic.Name,
            TopicDescription = topic.TopicDescription,
            CreatedAt = topic.CreatedAt,
            PostsCount = topic.Posts.Count
        });
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<TopicResponse>> CreateTopic([FromBody] CreateTopicRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var topic = new Topic
        {
            Name = request.Name,
            TopicDescription = request.TopicDescription
        };

        _context.Topics.Add(topic);
        await _context.SaveChangesAsync();

        return Ok(new TopicResponse
        {
            Id = topic.Id,
            Name = topic.Name,
            TopicDescription = topic.TopicDescription,
            CreatedAt = topic.CreatedAt,
            PostsCount = 0
        });
    }

    [HttpGet("{topicId:guid}/posts")]
    public async Task<ActionResult<List<TopicPostResponse>>> GetTopicPosts(Guid topicId)
    {
        var currentUserId = GetCurrentUserId();

        var topic = await _context.Topics.FindAsync(topicId);
        if (topic == null)
        {
            return NotFound(new { message = "Topic not found" });
        }

        var posts = await _context.TopicPosts
            .Where(tp => tp.TopicId == topicId)
            .Include(tp => tp.Author)
            .Include(tp => tp.Topic)
            .Include(tp => tp.Comments)
            .Include(tp => tp.Likes)
            .OrderByDescending(tp => tp.CreatedAt)
            .ToListAsync();

        var response = posts.Select(tp => new TopicPostResponse
        {
            Id = tp.Id,
            Content = tp.Content,
            LikesCount = tp.LikesCount,
            CreatedAt = tp.CreatedAt,
            Author = new UserSummary
            {
                Id = tp.Author.Id,
                Username = tp.Author.Username,
                DisplayName = tp.Author.DisplayName,
                ProfileImageUrl = tp.Author.ProfileImageUrl
            },
            Topic = new TopicSummary
            {
                Id = tp.Topic.Id,
                Name = tp.Topic.Name,
                TopicDescription = tp.Topic.TopicDescription
            },
            IsLikedByCurrentUser = currentUserId.HasValue && tp.Likes.Any(l => l.UserId == currentUserId.Value),
            CommentsCount = tp.Comments.Count
        }).ToList();

        return Ok(response);
    }

    [HttpPost("{topicId:guid}/posts")]
    [Authorize]
    public async Task<ActionResult<TopicPostResponse>> CreateTopicPost(Guid topicId, [FromBody] CreateTopicPostRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var topic = await _context.Topics.FindAsync(topicId);
        if (topic == null)
        {
            return NotFound(new { message = "Topic not found" });
        }

        var user = await _context.Users.FindAsync(currentUserId.Value);
        if (user == null)
        {
            return Unauthorized();
        }

        var topicPost = new TopicPost
        {
            TopicId = topicId,
            AuthorId = currentUserId.Value,
            Content = request.Content
        };

        _context.TopicPosts.Add(topicPost);
        await _context.SaveChangesAsync();

        return Ok(new TopicPostResponse
        {
            Id = topicPost.Id,
            Content = topicPost.Content,
            LikesCount = topicPost.LikesCount,
            CreatedAt = topicPost.CreatedAt,
            Author = new UserSummary
            {
                Id = user.Id,
                Username = user.Username,
                DisplayName = user.DisplayName,
                ProfileImageUrl = user.ProfileImageUrl
            },
            Topic = new TopicSummary
            {
                Id = topic.Id,
                Name = topic.Name,
                TopicDescription = topic.TopicDescription
            },
            IsLikedByCurrentUser = false,
            CommentsCount = 0
        });
    }
}
