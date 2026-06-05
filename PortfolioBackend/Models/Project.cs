using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PortfolioBackend.Models;

public class Project
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    public string? LongDescription { get; set; }

    public string? Problem { get; set; }

    public string? Solution { get; set; }

    public string? Role { get; set; }

    public string? Technologies { get; set; } // Store as JSON or comma-separated

    public string? Features { get; set; } // Store as JSON or comma-separated

    public string? Challenges { get; set; }

    public string? DemoUrl { get; set; }

    public string? GithubUrl { get; set; }

    public string? ImageUrl { get; set; }

    public string? Category { get; set; }

    public string? Date { get; set; }

    public bool IsFeatured { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}