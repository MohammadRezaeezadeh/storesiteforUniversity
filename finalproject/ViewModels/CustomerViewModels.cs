using System.ComponentModel.DataAnnotations;

namespace finalproject.ViewModels;

public class ProfileViewModel
{
    [Display(Name = "نام کاربری")]
    public string UserName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "ایمیل نامعتبر است")]
    [Display(Name = "ایمیل")]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "تلفن")]
    public string? Phone { get; set; }

    [StringLength(500)]
    [Display(Name = "آدرس")]
    public string? Address { get; set; }
}

public class MyOrdersViewModel
{
    public List<OrderSummaryViewModel> Orders { get; set; } = new();
}

public class OrderSummaryViewModel
{
    public int Id { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int ItemCount { get; set; }
}

public class OrderDetailViewModel
{
    public int Id { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderItemDetailViewModel> Items { get; set; } = new();
}

public class OrderItemDetailViewModel
{
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImage { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Subtotal => Quantity * Price;
}
