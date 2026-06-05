using System;
using System.ComponentModel.DataAnnotations;

namespace PortfolioBackend.Models;

public class Certification
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Issuer { get; set; }

    public string? Description { get; set; }

    public string? Date { get; set; }

    [StringLength(500)]
    public string? CertificateUrl { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    public string? CredentialId { get; set; }

    [StringLength(500)]
    public string? CredentialUrl { get; set; }

    public int DisplayOrder { get; set; } = 0;

    public bool IsVisible { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}