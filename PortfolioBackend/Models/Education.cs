using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortfolioBackend.Models;

public class Education
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Degree { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Institution { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Duration { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Achievements { get; set; }

    public int DisplayOrder { get; set; } = 0;

    [Column(TypeName = "timestamp with time zone")]
    public DateTime? StartDate { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime? EndDate { get; set; }
}