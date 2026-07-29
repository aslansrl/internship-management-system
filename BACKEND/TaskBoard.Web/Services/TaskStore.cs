using TaskBoard.Web.Models;

namespace TaskBoard.Web.Services;

public class TaskStore
{
    private readonly object _taskLock = new();

    private readonly List<TaskItem> _tasks =
    [
        new()
        {
            Id = 1,
            Title = "Staj raporu arayüzünü düzenle",
            Description = "Rapor formunun masaüstü ve mobil görünümünü iyileştir.",
            Priority = "Yüksek",
            Status = "Devam Ediyor",
            CreatedAt = new DateTime(2026, 7, 18)
        },
        new()
        {
            Id = 2,
            Title = "API taslağını hazırla",
            Description = "Görev işlemleri için kullanılacak endpoint listesini çıkar.",
            Priority = "Orta",
            Status = "Açık",
            CreatedAt = new DateTime(2026, 7, 19)
        },
        new()
        {
            Id = 3,
            Title = "MVC klasör yapısını oluştur",
            Description = "Controller, model ve view dosyalarını sorumluluklarına göre ayır.",
            Priority = "Düşük",
            Status = "Tamamlandı",
            CreatedAt = new DateTime(2026, 7, 20)
        }
    ];

    public IReadOnlyList<TaskItem> GetAll()
    {
        lock (_taskLock)
        {
            return _tasks
                .OrderByDescending(task => task.Id)
                .Select(Clone)
                .ToList();
        }
    }

    public TaskItem Create(string title, string priority, string? description)
    {
        lock (_taskLock)
        {
            var task = new TaskItem
            {
                Id = _tasks.Count == 0 ? 1 : _tasks.Max(item => item.Id) + 1,
                Title = title.Trim(),
                Description = description?.Trim() ?? string.Empty,
                Priority = priority,
                Status = "Açık",
                CreatedAt = DateTime.Now
            };

            _tasks.Add(task);
            return Clone(task);
        }
    }

    public TaskItem? UpdateStatus(int id, string status)
    {
        lock (_taskLock)
        {
            TaskItem? task = _tasks.FirstOrDefault(item => item.Id == id);

            if (task is null)
            {
                return null;
            }

            task.Status = status;
            return Clone(task);
        }
    }

    private static TaskItem Clone(TaskItem task)
    {
        return new TaskItem
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            Status = task.Status,
            CreatedAt = task.CreatedAt
        };
    }
}
