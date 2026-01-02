using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Realspace_API_v2.Data;
using Realspace_API_v2.DTOs;
using Realspace_API_v2.Models;

namespace Realspace_API_v2.Controllers;

[ApiController]
[Route("api/list")]
[Authorize]
public class ListController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ListController(ApplicationDbContext context)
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
    public async Task<ActionResult<List<ListItemResponse>>> GetListItems()
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var listItems = await _context.ListItems
            .Where(li => li.UserId == currentUserId.Value)
            .OrderByDescending(li => li.CreatedAt)
            .ToListAsync();

        var response = listItems.Select(li => new ListItemResponse
        {
            Id = li.Id,
            Action = li.Action,
            Subject = li.Subject,
            IsPublic = li.IsPublic,
            CreatedAt = li.CreatedAt
        }).ToList();

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<ListItemResponse>> CreateListItem([FromBody] CreateListItemRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var listItem = new ListItem
        {
            UserId = currentUserId.Value,
            Action = request.Action,
            Subject = request.Subject,
            IsPublic = request.IsPublic
        };

        _context.ListItems.Add(listItem);
        await _context.SaveChangesAsync();

        return Ok(new ListItemResponse
        {
            Id = listItem.Id,
            Action = listItem.Action,
            Subject = listItem.Subject,
            IsPublic = listItem.IsPublic,
            CreatedAt = listItem.CreatedAt
        });
    }

    [HttpDelete("{listItemId:guid}")]
    public async Task<ActionResult> DeleteListItem(Guid listItemId)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var listItem = await _context.ListItems.FindAsync(listItemId);

        if (listItem == null)
        {
            return NotFound(new ApiError("List item not found"));
        }

        if (listItem.UserId != currentUserId.Value)
        {
            return Forbid();
        }

        _context.ListItems.Remove(listItem);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
