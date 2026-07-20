using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace finalproject.Models;

public class News
{
    public int Id { get; set; }

    [Required(ErrorMessage = "عنوان خبر الزامی است")]
    [StringLength(300)]
    [Display(Name = "عنوان")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "محتوای خبر الزامی است")]
    [Display(Name = "محتوا")]
    public string Content { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "تصویر")]
    public string? ImageUrl { get; set; }

    [Required(ErrorMessage = "نام نویسنده الزامی است")]
    [StringLength(100)]
    [Display(Name = "نویسنده")]
    public string AuthorName { get; set; } = string.Empty;

    [Display(Name = "دسته‌بندی")]
    public int NewsCategoryId { get; set; }

    [Display(Name = "منتشر شده")]
    public bool IsPublished { get; set; } = false;

    [Display(Name = "تاریخ ایجاد")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("NewsCategoryId")]
    public NewsCategory Category { get; set; } = null!;
}
