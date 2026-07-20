using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace finalproject.Models;

public class Comment
{
    public int Id { get; set; }

    [Display(Name = "محصول")]
    public int ProductId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "نام کاربر")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "امتیاز الزامی است")]
    [Range(1, 5, ErrorMessage = "امتیاز باید بین ۱ تا ۵ باشد")]
    [Display(Name = "امتیاز")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "متن نظر الزامی است")]
    [StringLength(1000)]
    [Display(Name = "متن نظر")]
    public string Text { get; set; } = string.Empty;

    [Display(Name = "تایید شده")]
    public bool IsApproved { get; set; } = false;

    [Display(Name = "تاریخ ایجاد")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("ProductId")]
    public Product Product { get; set; } = null!;
}
