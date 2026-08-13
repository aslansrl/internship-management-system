using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Web.Dtos;

public class UpdateTaskRequest
{
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(80, ErrorMessage = "Başlık en fazla 80 karakter olabilir.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Başlık yalnızca boşluklardan oluşamaz.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Öncelik zorunludur.")]
    [RegularExpression(
        "^(Düşük|Orta|Yüksek)$",
        ErrorMessage = "Öncelik Düşük, Orta veya Yüksek olmalıdır.")]
    public string Priority { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Görev sürümü geçersizdir.")]
    public int Version { get; set; }
}
