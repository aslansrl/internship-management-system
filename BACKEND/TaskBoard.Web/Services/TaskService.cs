using Microsoft.EntityFrameworkCore;
using TaskBoard.Web.Data;
using TaskBoard.Web.Dtos;
using TaskBoard.Web.Models;

namespace TaskBoard.Web.Services;

public class TaskService(TaskBoardDbContext dbContext) : ITaskService
{
    public async Task<IReadOnlyList<TaskResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await dbContext.TaskItems
            .AsNoTracking()
            .OrderByDescending(task => task.Id)
            .Select(task => new TaskResponse(
                task.Id,
                task.Title,
                task.Description,
                task.Priority,
                task.Status,
                task.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskResponse?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.TaskItems
            .AsNoTracking()
            .Where(task => task.Id == id)
            .Select(task => new TaskResponse(
                task.Id,
                task.Title,
                task.Description,
                task.Priority,
                task.Status,
                task.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<TaskResponse> CreateAsync(
        CreateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Priority = request.Priority,
            Status = "Açık"
        };

        dbContext.TaskItems.Add(task);
        await dbContext.SaveChangesAsync(cancellationToken);

        return TaskResponse.FromModel(task);
    }

    public async Task<TaskResponse?> UpdateAsync(
        int id,
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        TaskItem? task = await FindTaskAsync(id, cancellationToken);

        if (task is null)
        {
            return null;
        }

        task.Title = request.Title.Trim();
        task.Priority = request.Priority;
        task.Description = request.Description?.Trim() ?? string.Empty;

        await dbContext.SaveChangesAsync(cancellationToken);

        return TaskResponse.FromModel(task);
    }

    public async Task<TaskResponse?> UpdateStatusAsync(
        int id,
        UpdateTaskStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        TaskItem? task = await FindTaskAsync(id, cancellationToken);

        if (task is null)
        {
            return null;
        }

        task.Status = request.Status;
        await dbContext.SaveChangesAsync(cancellationToken);

        return TaskResponse.FromModel(task);
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        TaskItem? task = await FindTaskAsync(id, cancellationToken);

        if (task is null)
        {
            return false;
        }

        dbContext.TaskItems.Remove(task);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private Task<TaskItem?> FindTaskAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return dbContext.TaskItems
            .FirstOrDefaultAsync(task => task.Id == id, cancellationToken);
    }
}
