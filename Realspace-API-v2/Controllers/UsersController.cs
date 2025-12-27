using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Realspace_API_v2.Data;
using Realspace_API_v2.DTOs;

namespace Realspace_API_v2.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UsersController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("{userId:guid}")]
    public async Task<ActionResult<UserResponse>> GetUser(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        return Ok(new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            DisplayName = user.DisplayName,
            Bio = user.Bio,
            ProfileImageUrl = user.ProfileImageUrl,
            CreatedAt = user.CreatedAt
        });
    }

    [HttpPut("{userId:guid}")]
    [Authorize]
    public async Task<ActionResult<UserResponse>> UpdateUser(Guid userId, [FromBody] UpdateUserRequest request)
    {
        var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (currentUserIdClaim == null || !Guid.TryParse(currentUserIdClaim, out var currentUserId))
        {
            return Unauthorized();
        }

        if (currentUserId != userId)
        {
            return Forbid();
        }

        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        if (request.DisplayName != null)
        {
            user.DisplayName = request.DisplayName;
        }

        if (request.Bio != null)
        {
            user.Bio = request.Bio;
        }

        if (request.ProfileImageUrl != null)
        {
            user.ProfileImageUrl = request.ProfileImageUrl;
        }

        await _context.SaveChangesAsync();

        return Ok(new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            DisplayName = user.DisplayName,
            Bio = user.Bio,
            ProfileImageUrl = user.ProfileImageUrl,
            CreatedAt = user.CreatedAt
        });
    }

    [HttpGet("{userId:guid}/posts")]
    [Authorize]
    public async Task<ActionResult<List<PostResponse>>> GetUserPosts(Guid userId)
    {
        var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        Guid? currentUserId = null;
        if (currentUserIdClaim != null && Guid.TryParse(currentUserIdClaim, out var parsedId))
        {
            currentUserId = parsedId;
        }

        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        var posts = await _context.Posts
            .Where(p => p.AuthorId == userId)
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
}
