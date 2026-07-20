using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace finalproject.Models;

public class TicketReply
{
    public int Id { get; set; }

    [Display(Name = "تیکت")]
    public int TicketId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Display(Name = "پاسخ مدیر")]
    public bool IsAdmin { get; set; }

    [Required(ErrorMessage = "متن پاسخ الزامی است")]
    [Display(Name = "متن پاسخ")]
    public string Message { get; set; } = string.Empty;

    [Display(Name = "تاریخ ایجاد")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("TicketId")]
    public Ticket Ticket { get; set; } = null!;
}
