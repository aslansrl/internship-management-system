using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Web.Dtos;

public sealed class TaskQuery
{
    [StringLength(80, ErrorMessage = "Arama metni en fazla 80 karakter olabilir.")]
    public string? Search { get; set; }

    [RegularExpression(
        "^(Açık|Devam Ediyor|Tamamlandı)$",
        ErrorMessage = "Durum Açık, Devam Ediyor veya Tamamlandı olmalıdır.")]
    public string? Status { get; set; }

    [RegularExpression(
        "^(Düşük|Orta|Yüksek)$",
        ErrorMessage = "Öncelik Düşük, Orta veya Yüksek olmalıdır.")]
    public string? Priority { get; set; }

    [RegularExpression(
        "^(overdue|today|upcoming|none)$",
        ErrorMessage = "Son tarih filtresi overdue, today, upcoming veya none olmalıdır.")]
    public string? DueDate { get; set; }

    [Range(1, 10000, ErrorMessage = "Sayfa numarası 1 veya daha büyük olmalıdır.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "Sayfa boyutu 1 ile 100 arasında olmalıdır.")]
    public int PageSize { get; set; } = 10;

    [RegularExpression(
        "^(asc|desc)$",
        ErrorMessage = "Sıralama asc veya desc olmalıdır.")]
    public string SortOrder { get; set; } = "desc";
}
