using System.ComponentModel.DataAnnotations;

namespace cw10.DTOs;

public class CreateUpdateDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = null!;

    [Required]
    [Range(0.1, 100.0)]
    public double Weight { get; set; }

    [Required]
    [Range(0, 120)]
    public int Warranty { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}