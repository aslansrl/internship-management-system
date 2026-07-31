using Microsoft.EntityFrameworkCore;
using TaskBoard.Web.Data;
using TaskBoard.Web.Models;

namespace TaskBoard.Web.Services;

public class TaskService(TaskBoardDbContext dbContext)
{
    public async Task<IReadOnlyList<TaskItem>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await dbContext.TaskItems
            .AsNoTracking()
            .OrderByDescending(task => task.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskItem> CreateAsync(
        string title,
        string priority,
        string? description,
        CancellationToken cancellationToken = default)
    {
        var task = new TaskItem
        {
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Priority = priority,
            Status = "Açık"
        };

        dbContext.TaskItems.Add(task);
        await dbContext.SaveChangesAsync(cancellationToken);

        return task;
    }

    public async Task<TaskItem?> UpdateStatusAsync(
        int id,
        string status,
        CancellationToken cancellationToken = default)
    {
        TaskItem? task = await dbContext.TaskItems
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (task is null)
        {
            return null;
        }

        task.Status = status;
        await dbContext.SaveChangesAsync(cancellationToken);

        return task;
    }
}
