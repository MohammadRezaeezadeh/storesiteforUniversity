using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace finalproject.Models;

public class ProductImage
{
    public int Id { get; set; }

    [Display(Name = "محصول")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "آدرس تصویر الزامی است")]
    [StringLength(200)]
    [Display(Name = "آدرس تصویر")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "ترتیب")]
    public int SortOrder { get; set; }

    [Display(Name = "تصویر اصلی")]
    public bool IsPrimary { get; set; } = false;

    [ForeignKey("ProductId")]
    public Product Product { get; set; } = null!;
}
