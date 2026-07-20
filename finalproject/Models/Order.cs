using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace finalproject.Models;

public class Order
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = "Pending";

    [StringLength(500)]
    [Display(Name = "آدرس")]
    public string? Address { get; set; }

    [StringLength(20)]
    [Display(Name = "تلفن")]
    public string? Phone { get; set; }

    [Display(Name = "تاریخ سفارش")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public IdentityUser User { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
