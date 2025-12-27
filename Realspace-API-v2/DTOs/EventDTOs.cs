using System.ComponentModel.DataAnnotations;

namespace Realspace_API_v2.DTOs;

// Request DTOs
public class CreateEventRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public Guid EntityId { get; set; }

    [MaxLength(2000)]
    public string? EventDescription { get; set; }

    [MaxLength(500)]
    public string? Link { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}

public class UpdateEventRequest
{
    [MaxLength(200)]
    public string? Name { get; set; }

    public DateTime? Date { get; set; }

    [MaxLength(2000)]
    public string? EventDescription { get; set; }

    [MaxLength(500)]
    public string? Link { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}

// Response DTOs
public class EventResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string? EventDescription { get; set; }
    public string? Link { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime? CreatedAt { get; set; }
    public EntitySummary Entity { get; set; } = null!;
}

public class EventSummary
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public EntitySummary Entity { get; set; } = null!;
}
