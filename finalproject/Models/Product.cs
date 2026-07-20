using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace finalproject.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام محصول الزامی است")]
    [StringLength(200)]
    [Display(Name = "نام")]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "توضیحات")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "قیمت الزامی است")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "قیمت")]
    public decimal Price { get; set; }

    [StringLength(200)]
    [Display(Name = "تصویر")]
    public string? ImageUrl { get; set; }

    [Display(Name = "دسته‌بندی")]
    public int CategoryId { get; set; }

    [Display(Name = "موجودی")]
    public int Stock { get; set; }

    [Display(Name = "فعال")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "تاریخ ایجاد")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("CategoryId")]
    public Category Category { get; set; } = null!;

    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public ICollection<ProductSpec> Specs { get; set; } = new List<ProductSpec>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
