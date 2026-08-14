using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Web.ViewModels;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(32, ErrorMessage = "Kullanıcı adı en fazla 32 karakter olabilir.")]
    [Display(Name = "Kullanıcı adı")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(100, ErrorMessage = "Şifre en fazla 100 karakter olabilir.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Oturumu açık tut")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
