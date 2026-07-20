using System.ComponentModel.DataAnnotations;

namespace finalproject.ViewModels;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "آدرس ارسال الزامی است")]
    [Display(Name = "آدرس ارسال")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "شماره تلفن الزامی است")]
    [Phone(ErrorMessage = "شماره تلفن نامعتبر است")]
    [Display(Name = "تلفن")]
    public string Phone { get; set; } = string.Empty;

    public List<CartItem> Items { get; set; } = new List<CartItem>();
    public decimal Total => Items.Sum(i => i.Price * i.Quantity);
    public int TotalItems => Items.Sum(i => i.Quantity);
}
