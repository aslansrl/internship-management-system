using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Web.Models;

public class TaskItem
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Priority { get; set; } = "Orta";

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Açık";

    public DateTime? DueDate { get; set; }

    public int Version { get; set; } = 1;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
