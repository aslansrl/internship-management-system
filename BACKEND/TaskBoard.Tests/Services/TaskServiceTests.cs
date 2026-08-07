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
    public async Task GetAllAsync_ShouldReturnAllTasks_InNewestIdOrder()
    {
        // Arrange
        dbContext.TaskItems.AddRange(
            CreateTask("First task"),
            CreateTask("Second task"),
            CreateTask("Third task"));
        await dbContext.SaveChangesAsync();

        // Act
        IReadOnlyList<TaskResponse> result = await service.GetAllAsync();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal(
            new[] { "Third task", "Second task", "First task" },
            result.Select(task => task.Title));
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

    private static TaskItem CreateTask(string title)
    {
        return new TaskItem
        {
            Title = title,
            Priority = "Orta",
            Status = "Açık",
            Description = string.Empty,
            CreatedAt = DateTime.UtcNow
        };
    }
}
