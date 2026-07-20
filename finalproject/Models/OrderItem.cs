using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace finalproject.Models;

public class OrderItem
{
    public int Id { get; set; }

    [Display(Name = "سفارش")]
    public int OrderId { get; set; }

    [Display(Name = "محصول")]
    public int ProductId { get; set; }

    [Display(Name = "تعداد")]
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "قیمت")]
    public decimal Price { get; set; }

    [ForeignKey("OrderId")]
    public Order Order { get; set; } = null!;

    [ForeignKey("ProductId")]
    public Product Product { get; set; } = null!;
}
