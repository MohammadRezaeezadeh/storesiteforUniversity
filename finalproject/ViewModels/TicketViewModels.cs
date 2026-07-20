using System.ComponentModel.DataAnnotations;

namespace finalproject.ViewModels;

public class TicketFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "عنوان تیکت الزامی است")]
    [StringLength(200)]
    [Display(Name = "عنوان")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "توضیحات تیکت الزامی است")]
    [Display(Name = "توضیحات")]
    public string Description { get; set; } = string.Empty;
}

public class TicketListViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int ReplyCount { get; set; }
}

public class TicketDetailViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string UserName { get; set; } = string.Empty;
    public List<TicketReplyViewModel> Replies { get; set; } = new();
}

public class TicketReplyViewModel
{
    public string UserName { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
