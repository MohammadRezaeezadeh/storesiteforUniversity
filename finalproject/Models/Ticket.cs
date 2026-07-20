using System.ComponentModel.DataAnnotations;

namespace finalproject.Models;

public class Ticket
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "عنوان تیکت الزامی است")]
    [StringLength(200)]
    [Display(Name = "عنوان")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "توضیحات تیکت الزامی است")]
    [Display(Name = "توضیحات")]
    public string Description { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "وضعیت")]
    public string Status { get; set; } = "Open";

    [Display(Name = "تاریخ ایجاد")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "تاریخ بروزرسانی")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TicketReply> Replies { get; set; } = new List<TicketReply>();
}
