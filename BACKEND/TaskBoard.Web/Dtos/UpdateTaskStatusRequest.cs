using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Web.Dtos;

public class UpdateTaskStatusRequest
{
    [Required(ErrorMessage = "Durum zorunludur.")]
    [RegularExpression(
        "^(Açık|Devam Ediyor|Tamamlandı)$",
        ErrorMessage = "Durum Açık, Devam Ediyor veya Tamamlandı olmalıdır.")]
    public string Status { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Görev sürümü geçersizdir.")]
    public int Version { get; set; }
}
