using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace finalproject.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام دسته‌بندی الزامی است")]
    [StringLength(100)]
    [Display(Name = "نام")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "توضیحات")]
    public string? Description { get; set; }

    [StringLength(200)]
    [Display(Name = "تصویر")]
    public string? ImageUrl { get; set; }

    [Display(Name = "ترتیب")]
    public int SortOrder { get; set; }

    [Display(Name = "فعال")]
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
