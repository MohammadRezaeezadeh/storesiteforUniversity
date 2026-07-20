using System.ComponentModel.DataAnnotations;

namespace finalproject.Models;

public class SliderImage
{
    public int Id { get; set; }

    [StringLength(100)]
    [Display(Name = "عنوان")]
    public string? Title { get; set; }

    [StringLength(200)]
    [Display(Name = "زیرعنوان")]
    public string? Subtitle { get; set; }

    [Required(ErrorMessage = "آدرس تصویر الزامی است")]
    [StringLength(200)]
    [Display(Name = "آدرس تصویر")]
    public string ImageUrl { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "لینک")]
    public string? LinkUrl { get; set; }

    [Display(Name = "ترتیب")]
    public int SortOrder { get; set; }

    [Display(Name = "فعال")]
    public bool IsActive { get; set; } = true;
}
