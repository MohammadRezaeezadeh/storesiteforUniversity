using System.ComponentModel.DataAnnotations;

namespace finalproject.Models;

public class NewsCategory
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

    public ICollection<News> News { get; set; } = new List<News>();
}
