using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using TaskBoard.Web.Data;
using TaskBoard.Web.Dtos;
using TaskBoard.Web.Models;
using TaskBoard.Web.Services;
using Xunit;

namespace TaskBoard.Tests.Services;

public sealed class TaskServiceTests : IAsyncLifetime
{
    private SqliteConnection connection = null!;
    private TaskBoardDbContext dbContext = null!;
    private TaskService service = null!;

    public async Task InitializeAsync()
    {
        connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<TaskBoardDbContext>()
            .UseSqlite(connection)
            .Options;

        dbContext = new TaskBoardDbContext(options);
        await dbContext.Database.EnsureCreatedAsync();
        service = new TaskService(dbContext, NullLogger<TaskService>.Instance);
    }

    public async Task DisposeAsync()
    {
        await dbContext.DisposeAsync();
        await connection.DisposeAsync();
    }

    [Fact]
    public async Task CreateAsync_ShouldRejectEmptyTitle()
    {
        // Arrange
        var request = new CreateTaskRequest
        {
            Title = "   ",
            Priority = "Orta"
        };

        // Act
        Task act() => service.CreateAsync(request);

        // Assert
        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(act);
        Assert.Contains("Başlık", exception.Message);
    }

    [Fact]
    public async Task CreateAsync_ShouldSaveTask_WhenRequestIsValid()
    {
        // Arrange
        var request = new CreateTaskRequest
        {
            Title = "  Testleri çalıştır  ",
            Priority = "Yüksek",
            Description = "  Gün 19 doğrulaması  "
        };

        // Act
        TaskResponse result = await service.CreateAsync(request);

        // Assert
        TaskItem? savedTask = await dbContext.TaskItems.SingleOrDefaultAsync();
        Assert.NotNull(savedTask);
        Assert.Equal("Testleri çalıştır", result.Title);
        Assert.Equal("Gün 19 doğrulaması", savedTask.Description);
        Assert.Equal("Açık", savedTask.Status);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenTaskDoesNotExist()
    {
        // Arrange
        const int missingTaskId = 999;

        // Act
        bool result = await service.DeleteAsync(missingTaskId);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllTasks_InNewestCreatedAtOrder()
    {
        // Arrange
        dbContext.TaskItems.AddRange(
            CreateTask(
                "First task",
                createdAt: new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc)),
            CreateTask(
                "Second task",
                createdAt: new DateTime(2026, 8, 2, 0, 0, 0, DateTimeKind.Utc)),
            CreateTask(
                "Third task",
                createdAt: new DateTime(2026, 8, 3, 0, 0, 0, DateTimeKind.Utc)));
        await dbContext.SaveChangesAsync();

        // Act
        TaskPageResponse result = await service.GetAllAsync(CreateQuery());

        // Assert
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(
            new[] { "Third task", "Second task", "First task" },
            result.Items.Select(task => task.Title));
    }

    [Fact]
    public async Task GetAllAsync_ShouldSearchTitleAndDescription()
    {
        // Arrange
        dbContext.TaskItems.AddRange(
            CreateTask("Write API tests", description: "Cover pagination"),
            CreateTask("Prepare demo", description: "Explain backend API"),
            CreateTask("Update styles", description: "Responsive layout"));
        await dbContext.SaveChangesAsync();

        // Act
        TaskPageResponse result = await service.GetAllAsync(
            CreateQuery(search: "API"));

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, task =>
            Assert.Contains(
                "api",
                $"{task.Title} {task.Description}".ToLowerInvariant()));
    }

    [Fact]
    public async Task GetAllAsync_ShouldApplyStatusAndPriorityFilters()
    {
        // Arrange
        dbContext.TaskItems.AddRange(
            CreateTask("Matching task", "Yüksek", "Tamamlandı"),
            CreateTask("Wrong status", "Yüksek", "Açık"),
            CreateTask("Wrong priority", "Düşük", "Tamamlandı"));
        await dbContext.SaveChangesAsync();

        // Act
        TaskPageResponse result = await service.GetAllAsync(
            CreateQuery(status: "Tamamlandı", priority: "Yüksek"));

        // Assert
        TaskResponse task = Assert.Single(result.Items);
        Assert.Equal("Matching task", task.Title);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnRequestedPageAndTotalCounts()
    {
        // Arrange
        for (int index = 1; index <= 12; index++)
        {
            dbContext.TaskItems.Add(CreateTask(
                $"Task {index:00}",
                createdAt: new DateTime(2026, 8, index, 0, 0, 0, DateTimeKind.Utc)));
        }
        await dbContext.SaveChangesAsync();

        // Act
        TaskPageResponse result = await service.GetAllAsync(
            CreateQuery(page: 2, pageSize: 5));

        // Assert
        Assert.Equal(12, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(2, result.Page);
        Assert.Equal(5, result.Items.Count);
        Assert.Equal("Task 07", result.Items[0].Title);
    }

    [Theory]
    [InlineData("asc", "Oldest")]
    [InlineData("desc", "Newest")]
    public async Task GetAllAsync_ShouldSortByCreatedAt(
        string sortOrder,
        string expectedFirstTitle)
    {
        // Arrange
        dbContext.TaskItems.AddRange(
            CreateTask(
                "Oldest",
                createdAt: new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc)),
            CreateTask(
                "Newest",
                createdAt: new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc)));
        await dbContext.SaveChangesAsync();

        // Act
        TaskPageResponse result = await service.GetAllAsync(
            CreateQuery(sortOrder: sortOrder));

        // Assert
        Assert.Equal(expectedFirstTitle, result.Items[0].Title);
    }

    [Fact]
    public async Task GetAllAsync_ShouldRejectUnsupportedPageSize()
    {
        // Arrange
        TaskQuery query = CreateQuery(pageSize: 15);

        // Act
        Task act() => service.GetAllAsync(query);

        // Assert
        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(act);
        Assert.Contains("5, 10 veya 20", exception.Message);
    }

    [Fact]
    public async Task GetAllAsync_ShouldClampPage_WhenRequestedPageIsTooHigh()
    {
        // Arrange
        dbContext.TaskItems.AddRange(
            CreateTask("First"),
            CreateTask("Second"));
        await dbContext.SaveChangesAsync();

        // Act
        TaskPageResponse result = await service.GetAllAsync(
            CreateQuery(page: 99, pageSize: 5));

        // Assert
        Assert.Equal(1, result.Page);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(2, result.Items.Count);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnGlobalSummary()
    {
        // Arrange
        dbContext.TaskItems.AddRange(
            CreateTask("Open 1", status: "Açık"),
            CreateTask("Open 2", status: "Açık"),
            CreateTask("Progress", status: "Devam Ediyor"),
            CreateTask("Done", status: "Tamamlandı"));
        await dbContext.SaveChangesAsync();

        // Act
        TaskPageResponse result = await service.GetAllAsync(CreateQuery());

        // Assert
        Assert.Equal(4, result.Summary.Total);
        Assert.Equal(2, result.Summary.Open);
        Assert.Equal(1, result.Summary.InProgress);
        Assert.Equal(1, result.Summary.Completed);
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldMarkTaskAsDone_WhenTaskExists()
    {
        // Arrange
        TaskItem task = CreateTask("Complete deployment checklist");
        dbContext.TaskItems.Add(task);
        await dbContext.SaveChangesAsync();
        var request = new UpdateTaskStatusRequest { Status = "Tamamlandı" };

        // Act
        TaskResponse? result = await service.UpdateStatusAsync(task.Id, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Tamamlandı", result!.Status);
        Assert.Equal("Tamamlandı", task.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldReturnNull_WhenTaskDoesNotExist()
    {
        // Arrange
        var request = new UpdateTaskStatusRequest { Status = "Tamamlandı" };

        // Act
        TaskResponse? result = await service.UpdateStatusAsync(999, request);

        // Assert
        Assert.Null(result);
    }

    private static TaskQuery CreateQuery(
        string? search = null,
        string? status = null,
        string? priority = null,
        int page = 1,
        int pageSize = 10,
        string sortOrder = "desc")
    {
        return new TaskQuery
        {
            Search = search,
            Status = status,
            Priority = priority,
            Page = page,
            PageSize = pageSize,
            SortOrder = sortOrder
        };
    }

    private static TaskItem CreateTask(
        string title,
        string priority = "Orta",
        string status = "Açık",
        string description = "",
        DateTime? createdAt = null)
    {
        return new TaskItem
        {
            Title = title,
            Priority = priority,
            Status = status,
            Description = description,
            CreatedAt = createdAt ?? DateTime.UtcNow
        };
    }
}
