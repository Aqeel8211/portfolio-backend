using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortfolioBackend.Models;

public class Achievement
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? IconName { get; set; }

    public string? Year { get; set; }

    public int DisplayOrder { get; set; } = 0;

    [Column(TypeName = "timestamp with time zone")]
    public DateTime? Date { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }
}