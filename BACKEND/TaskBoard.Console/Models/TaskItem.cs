namespace TaskBoard.ConsoleApp.Models;

public class TaskItem
{
    public int Id { get; }
    public string Title { get; }
    public string Priority { get; }
    public TaskStatus Status { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? CompletedAt { get; private set; }

    public TaskItem(int id, string title, string priority)
    {
        Id = id;
        Title = title;
        Priority = priority;
        Status = TaskStatus.Open;
        CreatedAt = DateTime.Now;
    }

    public void MarkAsDone()
    {
        Status = TaskStatus.Done;
        CompletedAt = DateTime.Now;
    }
}
