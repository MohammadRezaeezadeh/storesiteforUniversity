using System.ComponentModel.DataAnnotations;

namespace finalproject.ViewModels;

public class CommentFormViewModel
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "امتیاز الزامی است")]
    [Range(1, 5, ErrorMessage = "امتیاز باید بین ۱ تا ۵ باشد")]
    [Display(Name = "امتیاز")]
    public int Rating { get; set; } = 5;

    [Required(ErrorMessage = "متن نظر الزامی است")]
    [StringLength(1000)]
    [Display(Name = "متن نظر")]
    public string Text { get; set; } = string.Empty;
}

public class CommentDisplayViewModel
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsApproved { get; set; }
}
