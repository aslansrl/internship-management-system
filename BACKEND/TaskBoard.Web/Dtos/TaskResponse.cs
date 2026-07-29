using TaskBoard.Web.Models;

namespace TaskBoard.Web.Dtos;

public record TaskResponse(
    int Id,
    string Title,
    string Description,
    string Priority,
    string Status,
    DateTime CreatedAt)
{
    public static TaskResponse FromModel(TaskItem task)
    {
        return new TaskResponse(
            task.Id,
            task.Title,
            task.Description,
            task.Priority,
            task.Status,
            task.CreatedAt);
    }
}
