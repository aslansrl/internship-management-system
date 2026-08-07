using Microsoft.EntityFrameworkCore;
using TaskBoard.Web.Data;
using TaskBoard.Web.Dtos;
using TaskBoard.Web.Models;

namespace TaskBoard.Web.Services;

public class TaskService(
    TaskBoardDbContext dbContext,
    ILogger<TaskService> logger) : ITaskService
{
    private static readonly string[] AllowedPriorities = ["Düşük", "Orta", "Yüksek"];
    private static readonly string[] AllowedStatuses = ["Açık", "Devam Ediyor", "Tamamlandı"];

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
        EnsureValidId(id);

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
        TaskInput input = NormalizeCreateRequest(request);

        logger.LogInformation(
            "Yeni görev oluşturuluyor. Title: {Title}, Priority: {Priority}",
            input.Title,
            input.Priority);

        TaskItem task = CreateTaskItem(input);

        dbContext.TaskItems.Add(task);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Görev oluşturuldu. TaskId: {TaskId}, Title: {Title}",
            task.Id,
            task.Title);

        return TaskResponse.FromModel(task);
    }

    public async Task<TaskResponse?> UpdateAsync(
        int id,
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        TaskInput input = NormalizeUpdateRequest(request);

        TaskItem? task = await FindTaskAsync(id, cancellationToken);

        if (task is null)
        {
            logger.LogWarning("Güncellenecek görev bulunamadı. TaskId: {TaskId}", id);
            return null;
        }

        logger.LogInformation(
            "Görev güncelleniyor. TaskId: {TaskId}, Title: {Title}, Priority: {Priority}",
            id,
            input.Title,
            input.Priority);

        ApplyTaskInput(task, input);

        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Görev güncellendi. TaskId: {TaskId}", id);

        return TaskResponse.FromModel(task);
    }

    public async Task<TaskResponse?> UpdateStatusAsync(
        int id,
        UpdateTaskStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        if (request is null)
        {
            throw new ArgumentException("Durum bilgisi zorunludur.");
        }

        string status = NormalizeStatus(request.Status);
        TaskItem? task = await FindTaskAsync(id, cancellationToken);

        if (task is null)
        {
            logger.LogWarning("Durumu güncellenecek görev bulunamadı. TaskId: {TaskId}", id);
            return null;
        }

        logger.LogInformation(
            "Görev durumu güncelleniyor. TaskId: {TaskId}, Status: {Status}",
            id,
            status);

        task.Status = status;
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Görev durumu güncellendi. TaskId: {TaskId}, Status: {Status}",
            id,
            status);

        return TaskResponse.FromModel(task);
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        TaskItem? task = await FindTaskAsync(id, cancellationToken);

        if (task is null)
        {
            logger.LogWarning("Silinecek görev bulunamadı. TaskId: {TaskId}", id);
            return false;
        }

        logger.LogInformation(
            "Görev siliniyor. TaskId: {TaskId}, Title: {Title}",
            id,
            task.Title);

        dbContext.TaskItems.Remove(task);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Görev silindi. TaskId: {TaskId}", id);

        return true;
    }

    private static void EnsureValidId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Görev kimliği pozitif bir sayı olmalıdır.");
        }
    }

    private static string NormalizeTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Başlık zorunludur.");
        }

        string normalizedTitle = title.Trim();

        if (normalizedTitle.Length > 80)
        {
            throw new ArgumentException("Başlık en fazla 80 karakter olabilir.");
        }

        return normalizedTitle;
    }

    private static string NormalizePriority(string? priority)
    {
        string normalizedPriority = priority?.Trim() ?? string.Empty;

        if (!AllowedPriorities.Contains(normalizedPriority, StringComparer.Ordinal))
        {
            throw new ArgumentException("Öncelik Düşük, Orta veya Yüksek olmalıdır.");
        }

        return normalizedPriority;
    }

    private static string NormalizeStatus(string? status)
    {
        string normalizedStatus = status?.Trim() ?? string.Empty;

        if (!AllowedStatuses.Contains(normalizedStatus, StringComparer.Ordinal))
        {
            throw new ArgumentException("Durum Açık, Devam Ediyor veya Tamamlandı olmalıdır.");
        }

        return normalizedStatus;
    }

    private static string NormalizeDescription(string? description)
    {
        string normalizedDescription = description?.Trim() ?? string.Empty;

        if (normalizedDescription.Length > 500)
        {
            throw new ArgumentException("Açıklama en fazla 500 karakter olabilir.");
        }

        return normalizedDescription;
    }

    private static TaskInput NormalizeCreateRequest(CreateTaskRequest? request)
    {
        if (request is null)
        {
            throw new ArgumentException("Görev bilgileri zorunludur.");
        }

        return NormalizeTaskInput(request.Title, request.Priority, request.Description);
    }

    private static TaskInput NormalizeUpdateRequest(UpdateTaskRequest? request)
    {
        if (request is null)
        {
            throw new ArgumentException("Görev bilgileri zorunludur.");
        }

        return NormalizeTaskInput(request.Title, request.Priority, request.Description);
    }

    private static TaskInput NormalizeTaskInput(
        string? title,
        string? priority,
        string? description)
    {
        return new TaskInput(
            NormalizeTitle(title),
            NormalizePriority(priority),
            NormalizeDescription(description));
    }

    private static TaskItem CreateTaskItem(TaskInput input)
    {
        var task = new TaskItem { Status = "Açık" };
        ApplyTaskInput(task, input);
        return task;
    }

    private static void ApplyTaskInput(TaskItem task, TaskInput input)
    {
        task.Title = input.Title;
        task.Priority = input.Priority;
        task.Description = input.Description;
    }

    private Task<TaskItem?> FindTaskAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return dbContext.TaskItems
            .FirstOrDefaultAsync(task => task.Id == id, cancellationToken);
    }

    private readonly record struct TaskInput(
        string Title,
        string Priority,
        string Description);
}
