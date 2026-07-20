using System.ComponentModel.DataAnnotations;
using finalproject.Models;

namespace finalproject.ViewModels;

public class NewsCategoryViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام دسته‌بندی الزامی است")]
    [StringLength(100)]
    [Display(Name = "نام")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "توضیحات")]
    public string? Description { get; set; }

    [Display(Name = "ترتیب")]
    public int SortOrder { get; set; }

    [Display(Name = "فعال")]
    public bool IsActive { get; set; } = true;
}

public class NewsFormViewModel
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
    public bool IsPublished { get; set; }
}

public class NewsListItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int NewsCategoryId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Summary { get; set; } = string.Empty;
}
