using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Web.ViewModels;

public class CreateTaskViewModel
{
    [Display(Name = "Görev başlığı")]
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(80, ErrorMessage = "Başlık en fazla 80 karakter olabilir.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Başlık yalnızca boşluklardan oluşamaz.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Öncelik")]
    [Required(ErrorMessage = "Öncelik seçimi zorunludur.")]
    [RegularExpression(
        "^(Düşük|Orta|Yüksek)$",
        ErrorMessage = "Geçerli bir öncelik seçin.")]
    public string Priority { get; set; } = string.Empty;

    [Display(Name = "Açıklama")]
    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string? Description { get; set; }

    [Display(Name = "Son tarih")]
    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }
}
