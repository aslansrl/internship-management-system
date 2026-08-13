using Microsoft.EntityFrameworkCore;
using TaskBoard.Web.Data;
using TaskBoard.Web.Dtos;
using TaskBoard.Web.ErrorHandling;
using TaskBoard.Web.Models;

namespace TaskBoard.Web.Services;

public class TaskService(
    TaskBoardDbContext dbContext,
    ILogger<TaskService> logger) : ITaskService
{
    private static readonly int[] AllowedPageSizes = [5, 10, 20];
    private static readonly string[] AllowedPriorities = ["Düşük", "Orta", "Yüksek"];
    private static readonly string[] AllowedStatuses = ["Açık", "Devam Ediyor", "Tamamlandı"];

    public async Task<TaskPageResponse> GetAllAsync(
        TaskQuery query,
        CancellationToken cancellationToken = default)
    {
        ValidatedTaskQuery validatedQuery = ValidateQuery(query);
        IQueryable<TaskItem> filteredQuery = ApplyFilters(
            dbContext.TaskItems.AsNoTracking(),
            validatedQuery);

        int totalCount = await filteredQuery.CountAsync(cancellationToken);
        int totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)validatedQuery.PageSize);
        int requestedPage = totalPages == 0
            ? 1
            : Math.Min(validatedQuery.Page, totalPages);

        IQueryable<TaskItem> orderedQuery = validatedQuery.SortOrder == "asc"
            ? filteredQuery
                .OrderBy(task => task.CreatedAt)
                .ThenBy(task => task.Id)
            : filteredQuery
                .OrderByDescending(task => task.CreatedAt)
                .ThenByDescending(task => task.Id);

        List<TaskResponse> items = await orderedQuery
            .Skip((requestedPage - 1) * validatedQuery.PageSize)
            .Take(validatedQuery.PageSize)
            .Select(task => new TaskResponse(
                task.Id,
                task.Title,
                task.Description,
                task.Priority,
                task.Status,
                task.DueDate,
                task.CreatedAt,
                task.Version))
            .ToListAsync(cancellationToken);

        TaskSummaryResponse summary = await GetSummaryAsync(cancellationToken);

        return new TaskPageResponse(
            items,
            requestedPage,
            validatedQuery.PageSize,
            totalCount,
            totalPages,
            summary);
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
                task.DueDate,
                task.CreatedAt,
                task.Version))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<TaskResponse> CreateAsync(
        CreateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        TaskInput input = NormalizeCreateRequest(request);

        logger.LogInformation(
            "Yeni görev oluşturuluyor. Priority: {Priority}",
            input.Priority);

        TaskItem task = CreateTaskItem(input);

        dbContext.TaskItems.Add(task);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Görev oluşturuldu. TaskId: {TaskId}", task.Id);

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

        EnsureCurrentVersion(id, task.Version, request.Version);

        logger.LogInformation(
            "Görev güncelleniyor. TaskId: {TaskId}, Priority: {Priority}",
            id,
            input.Priority);

        ApplyTaskInput(task, input);
        task.Version++;

        await SaveChangesWithConflictHandlingAsync(id, cancellationToken);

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

        EnsureCurrentVersion(id, task.Version, request.Version);

        logger.LogInformation(
            "Görev durumu güncelleniyor. TaskId: {TaskId}, Status: {Status}",
            id,
            status);

        task.Status = status;
        task.Version++;
        await SaveChangesWithConflictHandlingAsync(id, cancellationToken);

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

        logger.LogInformation("Görev siliniyor. TaskId: {TaskId}", id);

        dbContext.TaskItems.Remove(task);
        await SaveChangesWithConflictHandlingAsync(id, cancellationToken);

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

    private static void EnsureCurrentVersion(
        int taskId,
        int currentVersion,
        int requestedVersion)
    {
        if (requestedVersion < 1)
        {
            throw new ArgumentException("Görev sürümü geçersizdir.");
        }

        if (currentVersion != requestedVersion)
        {
            throw new TaskConflictException(taskId);
        }
    }

    private static ValidatedTaskQuery ValidateQuery(TaskQuery? query)
    {
        if (query is null)
        {
            throw new ArgumentException("Sorgu bilgileri zorunludur.");
        }

        if (query.Page < 1)
        {
            throw new ArgumentException("Sayfa numarası 1 veya daha büyük olmalıdır.");
        }

        if (!AllowedPageSizes.Contains(query.PageSize))
        {
            throw new ArgumentException("Sayfa boyutu 5, 10 veya 20 olmalıdır.");
        }

        string? status = NormalizeOptionalFilter(
            query.Status,
            AllowedStatuses,
            "Durum Açık, Devam Ediyor veya Tamamlandı olmalıdır.");
        string? priority = NormalizeOptionalFilter(
            query.Priority,
            AllowedPriorities,
            "Öncelik Düşük, Orta veya Yüksek olmalıdır.");
        string? dueDate = NormalizeOptionalFilter(
            query.DueDate,
            ["overdue", "today", "upcoming", "none"],
            "Son tarih filtresi overdue, today, upcoming veya none olmalıdır.")
            ?.ToLowerInvariant();
        string sortOrder = query.SortOrder?.Trim().ToLowerInvariant() ?? "desc";

        if (sortOrder is not ("asc" or "desc"))
        {
            throw new ArgumentException("Sıralama asc veya desc olmalıdır.");
        }

        string? search = string.IsNullOrWhiteSpace(query.Search)
            ? null
            : query.Search.Trim();

        if (search?.Length > 80)
        {
            throw new ArgumentException("Arama metni en fazla 80 karakter olabilir.");
        }

        return new ValidatedTaskQuery(
            search,
            status,
            priority,
            dueDate,
            query.Page,
            query.PageSize,
            sortOrder);
    }

    private static string? NormalizeOptionalFilter(
        string? value,
        IReadOnlyCollection<string> allowedValues,
        string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        string normalizedValue = value.Trim();

        if (!allowedValues.Contains(normalizedValue))
        {
            throw new ArgumentException(errorMessage);
        }

        return normalizedValue;
    }

    private static IQueryable<TaskItem> ApplyFilters(
        IQueryable<TaskItem> query,
        ValidatedTaskQuery filters)
    {
        if (filters.Search is not null)
        {
            string pattern = $"%{filters.Search}%";
            query = query.Where(task =>
                EF.Functions.Like(task.Title, pattern) ||
                EF.Functions.Like(task.Description, pattern));
        }

        if (filters.Status is not null)
        {
            query = query.Where(task => task.Status == filters.Status);
        }

        if (filters.Priority is not null)
        {
            query = query.Where(task => task.Priority == filters.Priority);
        }

        DateTime today = DateTime.UtcNow.Date;

        query = filters.DueDate switch
        {
            "overdue" => query.Where(task =>
                task.DueDate.HasValue &&
                task.DueDate.Value < today &&
                task.Status != "Tamamlandı"),
            "today" => query.Where(task => task.DueDate == today),
            "upcoming" => query.Where(task => task.DueDate > today),
            "none" => query.Where(task => task.DueDate == null),
            _ => query
        };

        return query;
    }

    private async Task<TaskSummaryResponse> GetSummaryAsync(
        CancellationToken cancellationToken)
    {
        DateTime today = DateTime.UtcNow.Date;

        return await dbContext.TaskItems
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(group => new TaskSummaryResponse(
                group.Count(),
                group.Count(task => task.Status == "Açık"),
                group.Count(task => task.Status == "Devam Ediyor"),
                group.Count(task => task.Status == "Tamamlandı"),
                group.Count(task =>
                    task.DueDate.HasValue &&
                    task.DueDate.Value < today &&
                    task.Status != "Tamamlandı")))
            .SingleOrDefaultAsync(cancellationToken)
            ?? TaskSummaryResponse.Empty;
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

        return NormalizeTaskInput(
            request.Title,
            request.Priority,
            request.Description,
            request.DueDate);
    }

    private static TaskInput NormalizeUpdateRequest(UpdateTaskRequest? request)
    {
        if (request is null)
        {
            throw new ArgumentException("Görev bilgileri zorunludur.");
        }

        return NormalizeTaskInput(
            request.Title,
            request.Priority,
            request.Description,
            request.DueDate);
    }

    private static TaskInput NormalizeTaskInput(
        string? title,
        string? priority,
        string? description,
        DateTime? dueDate)
    {
        return new TaskInput(
            NormalizeTitle(title),
            NormalizePriority(priority),
            NormalizeDescription(description),
            NormalizeDueDate(dueDate));
    }

    private static DateTime? NormalizeDueDate(DateTime? dueDate)
    {
        if (!dueDate.HasValue)
        {
            return null;
        }

        DateTime normalizedDueDate = dueDate.Value.Date;

        if (normalizedDueDate.Year is < 2020 or > 2100)
        {
            throw new ArgumentException("Son tarih 2020 ile 2100 arasında olmalıdır.");
        }

        return normalizedDueDate;
    }

    private static TaskItem CreateTaskItem(TaskInput input)
    {
        var task = new TaskItem { Status = "Açık", Version = 1 };
        ApplyTaskInput(task, input);
        return task;
    }

    private static void ApplyTaskInput(TaskItem task, TaskInput input)
    {
        task.Title = input.Title;
        task.Priority = input.Priority;
        task.Description = input.Description;
        task.DueDate = input.DueDate;
    }

    private Task<TaskItem?> FindTaskAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return dbContext.TaskItems
            .FirstOrDefaultAsync(task => task.Id == id, cancellationToken);
    }

    private async Task SaveChangesWithConflictHandlingAsync(
        int taskId,
        CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new TaskConflictException(taskId);
        }
    }

    private readonly record struct TaskInput(
        string Title,
        string Priority,
        string Description,
        DateTime? DueDate);

    private readonly record struct ValidatedTaskQuery(
        string? Search,
        string? Status,
        string? Priority,
        string? DueDate,
        int Page,
        int PageSize,
        string SortOrder);
}
