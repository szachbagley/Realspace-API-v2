using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Realspace_API_v2.Data;
using Realspace_API_v2.DTOs;
using Event = Realspace_API_v2.Models.Event;

namespace Realspace_API_v2.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EventsController(ApplicationDbContext context)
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
    public async Task<ActionResult<List<EventResponse>>> GetEvents()
    {
        var events = await _context.Events
            .Include(e => e.Entity)
            .OrderByDescending(e => e.Date)
            .ToListAsync();

        var response = events.Select(e => new EventResponse
        {
            Id = e.Id,
            Name = e.Name,
            Date = e.Date,
            EventDescription = e.EventDescription,
            Link = e.Link,
            ImageUrl = e.ImageUrl,
            CreatedAt = e.CreatedAt,
            Entity = new EntitySummary
            {
                Id = e.Entity.Id,
                Name = e.Entity.Name,
                Address = e.Entity.Address,
                ImageUrl = e.Entity.ImageUrl
            }
        }).ToList();

        return Ok(response);
    }

    [HttpGet("{eventId:guid}")]
    public async Task<ActionResult<EventResponse>> GetEvent(Guid eventId)
    {
        var eventEntity = await _context.Events
            .Include(e => e.Entity)
            .FirstOrDefaultAsync(e => e.Id == eventId);

        if (eventEntity == null)
        {
            return NotFound(new { message = "Event not found" });
        }

        return Ok(new EventResponse
        {
            Id = eventEntity.Id,
            Name = eventEntity.Name,
            Date = eventEntity.Date,
            EventDescription = eventEntity.EventDescription,
            Link = eventEntity.Link,
            ImageUrl = eventEntity.ImageUrl,
            CreatedAt = eventEntity.CreatedAt,
            Entity = new EntitySummary
            {
                Id = eventEntity.Entity.Id,
                Name = eventEntity.Entity.Name,
                Address = eventEntity.Entity.Address,
                ImageUrl = eventEntity.Entity.ImageUrl
            }
        });
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<EventResponse>> CreateEvent([FromBody] CreateEventRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var entity = await _context.Entities.FindAsync(request.EntityId);
        if (entity == null)
        {
            return BadRequest(new { message = "Entity not found" });
        }

        var eventEntity = new Event
        {
            EntityId = request.EntityId,
            Name = request.Name,
            Date = request.Date,
            EventDescription = request.EventDescription,
            Link = request.Link,
            ImageUrl = request.ImageUrl
        };

        _context.Events.Add(eventEntity);
        await _context.SaveChangesAsync();

        return Ok(new EventResponse
        {
            Id = eventEntity.Id,
            Name = eventEntity.Name,
            Date = eventEntity.Date,
            EventDescription = eventEntity.EventDescription,
            Link = eventEntity.Link,
            ImageUrl = eventEntity.ImageUrl,
            CreatedAt = eventEntity.CreatedAt,
            Entity = new EntitySummary
            {
                Id = entity.Id,
                Name = entity.Name,
                Address = entity.Address,
                ImageUrl = entity.ImageUrl
            }
        });
    }

    [HttpPut("{eventId:guid}")]
    [Authorize]
    public async Task<ActionResult<EventResponse>> UpdateEvent(Guid eventId, [FromBody] UpdateEventRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var eventEntity = await _context.Events
            .Include(e => e.Entity)
            .FirstOrDefaultAsync(e => e.Id == eventId);

        if (eventEntity == null)
        {
            return NotFound(new { message = "Event not found" });
        }

        if (request.Name != null)
        {
            eventEntity.Name = request.Name;
        }

        if (request.Date.HasValue)
        {
            eventEntity.Date = request.Date.Value;
        }

        if (request.EventDescription != null)
        {
            eventEntity.EventDescription = request.EventDescription;
        }

        if (request.Link != null)
        {
            eventEntity.Link = request.Link;
        }

        if (request.ImageUrl != null)
        {
            eventEntity.ImageUrl = request.ImageUrl;
        }

        await _context.SaveChangesAsync();

        return Ok(new EventResponse
        {
            Id = eventEntity.Id,
            Name = eventEntity.Name,
            Date = eventEntity.Date,
            EventDescription = eventEntity.EventDescription,
            Link = eventEntity.Link,
            ImageUrl = eventEntity.ImageUrl,
            CreatedAt = eventEntity.CreatedAt,
            Entity = new EntitySummary
            {
                Id = eventEntity.Entity.Id,
                Name = eventEntity.Entity.Name,
                Address = eventEntity.Entity.Address,
                ImageUrl = eventEntity.Entity.ImageUrl
            }
        });
    }
}
