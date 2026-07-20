using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace finalproject.Models;

public class ProductSpec
{
    public int Id { get; set; }

    [Display(Name = "محصول")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "نام مشخصه الزامی است")]
    [StringLength(100)]
    [Display(Name = "نام مشخصه")]
    public string Key { get; set; } = string.Empty;

    [Required(ErrorMessage = "مقدار مشخصه الزامی است")]
    [StringLength(200)]
    [Display(Name = "مقدار")]
    public string Value { get; set; } = string.Empty;

    [Display(Name = "ترتیب")]
    public int SortOrder { get; set; }

    [ForeignKey("ProductId")]
    public Product Product { get; set; } = null!;
}
