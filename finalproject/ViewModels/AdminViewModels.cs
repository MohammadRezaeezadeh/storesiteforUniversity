using System.ComponentModel.DataAnnotations;

namespace finalproject.ViewModels;

public class AdminOrderListViewModel
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int ItemCount { get; set; }
}

public class AdminOrderDetailViewModel
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderItemDetailViewModel> Items { get; set; } = new();
}

public class SiteSettingViewModel
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class SliderFormViewModel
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
