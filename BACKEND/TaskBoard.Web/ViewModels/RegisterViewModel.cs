using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Web.ViewModels;

public sealed class RegisterViewModel
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(
        32,
        MinimumLength = 3,
        ErrorMessage = "Kullanıcı adı 3 ile 32 karakter arasında olmalıdır.")]
    [RegularExpression(
        @"^[a-zA-Z0-9çÇğĞıİöÖşŞüÜ._-]+$",
        ErrorMessage = "Kullanıcı adı yalnızca harf, rakam, nokta, tire ve alt çizgi içerebilir.")]
    [Display(Name = "Kullanıcı adı")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(
        100,
        MinimumLength = 8,
        ErrorMessage = "Şifre en az 8 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
    [Display(Name = "Şifre tekrarı")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
