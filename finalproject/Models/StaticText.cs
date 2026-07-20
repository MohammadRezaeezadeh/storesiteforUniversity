using System.ComponentModel.DataAnnotations;

namespace finalproject.Models;

public class StaticText
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Key { get; set; } = string.Empty;

    [Required]
    public string Value { get; set; } = string.Empty;

    [StringLength(10)]
    public string Language { get; set; } = "fa";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
