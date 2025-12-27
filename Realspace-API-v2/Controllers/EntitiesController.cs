using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Realspace_API_v2.Data;
using Realspace_API_v2.DTOs;
using Entity = Realspace_API_v2.Models.Entity;

namespace Realspace_API_v2.Controllers;

[ApiController]
[Route("api/entities")]
public class EntitiesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EntitiesController(ApplicationDbContext context)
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
    public async Task<ActionResult<List<EntityResponse>>> GetEntities()
    {
        var entities = await _context.Entities
            .Include(e => e.Events)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();

        var response = entities.Select(e => new EntityResponse
        {
            Id = e.Id,
            Name = e.Name,
            Address = e.Address,
            ImageUrl = e.ImageUrl,
            CreatedAt = e.CreatedAt,
            EventsCount = e.Events.Count
        }).ToList();

        return Ok(response);
    }

    [HttpGet("{entityId:guid}")]
    public async Task<ActionResult<EntityResponse>> GetEntity(Guid entityId)
    {
        var entity = await _context.Entities
            .Include(e => e.Events)
            .FirstOrDefaultAsync(e => e.Id == entityId);

        if (entity == null)
        {
            return NotFound(new { message = "Entity not found" });
        }

        return Ok(new EntityResponse
        {
            Id = entity.Id,
            Name = entity.Name,
            Address = entity.Address,
            ImageUrl = entity.ImageUrl,
            CreatedAt = entity.CreatedAt,
            EventsCount = entity.Events.Count
        });
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<EntityResponse>> CreateEntity([FromBody] CreateEntityRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var entity = new Entity
        {
            Name = request.Name,
            Address = request.Address,
            ImageUrl = request.ImageUrl
        };

        _context.Entities.Add(entity);
        await _context.SaveChangesAsync();

        return Ok(new EntityResponse
        {
            Id = entity.Id,
            Name = entity.Name,
            Address = entity.Address,
            ImageUrl = entity.ImageUrl,
            CreatedAt = entity.CreatedAt,
            EventsCount = 0
        });
    }

    [HttpPut("{entityId:guid}")]
    [Authorize]
    public async Task<ActionResult<EntityResponse>> UpdateEntity(Guid entityId, [FromBody] UpdateEntityRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized();
        }

        var entity = await _context.Entities
            .Include(e => e.Events)
            .FirstOrDefaultAsync(e => e.Id == entityId);

        if (entity == null)
        {
            return NotFound(new { message = "Entity not found" });
        }

        if (request.Name != null)
        {
            entity.Name = request.Name;
        }

        if (request.Address != null)
        {
            entity.Address = request.Address;
        }

        if (request.ImageUrl != null)
        {
            entity.ImageUrl = request.ImageUrl;
        }

        await _context.SaveChangesAsync();

        return Ok(new EntityResponse
        {
            Id = entity.Id,
            Name = entity.Name,
            Address = entity.Address,
            ImageUrl = entity.ImageUrl,
            CreatedAt = entity.CreatedAt,
            EventsCount = entity.Events.Count
        });
    }
}
