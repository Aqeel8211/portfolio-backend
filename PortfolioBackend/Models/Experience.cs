using System;
using System.ComponentModel.DataAnnotations;

namespace PortfolioBackend.Models;

public class Experience
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Company { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Position { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Duration { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Achievements { get; set; }

    public string? Technologies { get; set; }

    public int DisplayOrder { get; set; } = 0;

    public DateTime? StartDate { get; set; }  // ← CHANGED: added ?

    public DateTime? EndDate { get; set; }

    public bool IsCurrent { get; set; } = false;
}