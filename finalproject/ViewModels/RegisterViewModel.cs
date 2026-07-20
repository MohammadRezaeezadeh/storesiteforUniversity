using System.ComponentModel.DataAnnotations;

namespace finalproject.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "نام کاربری الزامی است")]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "نام کاربری")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "ایمیل الزامی است")]
    [EmailAddress]
    [Display(Name = "ایمیل")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "رمز عبور الزامی است")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "رمز عبور باید حداقل ۶ کاراکتر باشد")]
    [DataType(DataType.Password)]
    [Display(Name = "رمز عبور")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "تأیید رمز عبور الزامی است")]
    [DataType(DataType.Password)]
    [Display(Name = "تأیید رمز عبور")]
    [Compare("Password", ErrorMessage = "رمز عبور و تأیید آن مطابقت ندارند")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
