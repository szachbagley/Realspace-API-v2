using System.ComponentModel.DataAnnotations;

namespace Realspace_API_v2.DTOs;

// Request DTOs
public class CreateEntityRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}

public class UpdateEntityRequest
{
    [MaxLength(200)]
    public string? Name { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}

// Response DTOs
public class EntityResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public DateTime? CreatedAt { get; set; }
    public int? EventsCount { get; set; }
}

public class EntitySummary
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
}
