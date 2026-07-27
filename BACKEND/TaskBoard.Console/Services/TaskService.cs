using TaskBoard.ConsoleApp.Models;
using TaskItemStatus = TaskBoard.ConsoleApp.Models.TaskStatus;

namespace TaskBoard.ConsoleApp.Services;

public class TaskService
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;

    public bool Add(string? title, string? priority, out string message)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            message = "Görev başlığı boş bırakılamaz.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(priority))
        {
            message = "Öncelik bilgisi boş bırakılamaz.";
            return false;
        }

        string normalizedTitle = title.Trim();
        bool hasDuplicate = _tasks.Any(task =>
            task.Title.Equals(normalizedTitle, StringComparison.OrdinalIgnoreCase));

        if (hasDuplicate)
        {
            message = "Aynı başlığa sahip bir görev zaten bulunuyor.";
            return false;
        }

        TaskItem task = new(_nextId, normalizedTitle, priority.Trim());
        _tasks.Add(task);
        _nextId++;

        message = $"'{task.Title}' görevi başarıyla eklendi.";
        return true;
    }

    public IReadOnlyList<TaskItem> GetAll()
    {
        return _tasks.ToList();
    }

    public IReadOnlyList<TaskItem> GetByStatus(TaskItemStatus status)
    {
        return _tasks
            .Where(task => task.Status == status)
            .ToList();
    }

    public bool MarkAsDone(int taskId, out string message)
    {
        TaskItem? task = _tasks.FirstOrDefault(item => item.Id == taskId);

        if (task is null)
        {
            message = "Belirtilen numarada bir görev bulunamadı.";
            return false;
        }

        if (task.Status == TaskItemStatus.Done)
        {
            message = "Bu görev daha önce tamamlanmış.";
            return false;
        }

        task.MarkAsDone();
        message = $"'{task.Title}' görevi tamamlandı.";
        return true;
    }

    public int Count()
    {
        return _tasks.Count();
    }
}
