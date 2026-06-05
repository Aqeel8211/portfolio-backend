using System.ComponentModel.DataAnnotations;

namespace PortfolioBackend.Models;

public class Skill
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty; // Frontend, Backend, Database, Tools, etc.

    [Range(0, 100)]
    public int Proficiency { get; set; } // 0-100

    public int DisplayOrder { get; set; } = 0;

    public string? IconName { get; set; }
}