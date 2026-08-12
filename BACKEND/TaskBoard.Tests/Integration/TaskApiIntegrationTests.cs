using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskBoard.Web.Dtos;
using Xunit;

namespace TaskBoard.Tests.Integration;

public sealed class TaskApiIntegrationTests
{
    [Fact]
    public async Task HealthEndpoint_ShouldReportHealthyDatabase()
    {
        // Arrange
        using var factory = new TaskBoardWebApplicationFactory();
        using HttpClient client = CreateClient(factory);

        // Act
        HttpResponseMessage response = await client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using JsonDocument payload = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());
        Assert.Equal("Healthy", payload.RootElement.GetProperty("status").GetString());
        JsonElement databaseCheck = Assert.Single(
            payload.RootElement.GetProperty("checks").EnumerateArray());
        Assert.Equal("database", databaseCheck.GetProperty("name").GetString());
        Assert.Equal("Healthy", databaseCheck.GetProperty("status").GetString());
    }

    [Fact]
    public async Task TasksEndpoint_ShouldReturnUnauthorized_WithoutUserHeader()
    {
        // Arrange
        using var factory = new TaskBoardWebApplicationFactory();
        using HttpClient client = CreateClient(factory);

        // Act
        HttpResponseMessage response = await client.GetAsync("/api/tasks");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Admin_ShouldCompleteTaskCrudFlow_ThroughHttpApi()
    {
        // Arrange
        using var factory = new TaskBoardWebApplicationFactory();
        using HttpClient client = CreateAuthenticatedClient(factory, "Admin");
        var createRequest = new CreateTaskRequest
        {
            Title = "Entegrasyon testini tamamla",
            Description = "HTTP üzerinden CRUD akışını doğrula.",
            Priority = "Yüksek",
            DueDate = DateTime.UtcNow.Date.AddDays(3)
        };

        // Act - Create
        HttpResponseMessage createResponse = await client.PostAsJsonAsync(
            "/api/tasks",
            createRequest);

        // Assert - Create
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        TaskResponse createdTask = Assert.IsType<TaskResponse>(
            await createResponse.Content.ReadFromJsonAsync<TaskResponse>());
        Assert.Equal(createRequest.Title, createdTask.Title);

        // Act - Update status and read back
        HttpResponseMessage statusResponse = await client.PatchAsJsonAsync(
            $"/api/tasks/{createdTask.Id}/status",
            new UpdateTaskStatusRequest { Status = "Tamamlandı" });
        TaskResponse? updatedTask = await client.GetFromJsonAsync<TaskResponse>(
            $"/api/tasks/{createdTask.Id}");

        // Assert - Update status
        Assert.Equal(HttpStatusCode.OK, statusResponse.StatusCode);
        Assert.NotNull(updatedTask);
        Assert.Equal("Tamamlandı", updatedTask!.Status);

        // Act - Delete
        HttpResponseMessage deleteResponse = await client.DeleteAsync(
            $"/api/tasks/{createdTask.Id}");
        HttpResponseMessage missingResponse = await client.GetAsync(
            $"/api/tasks/{createdTask.Id}");

        // Assert - Delete
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    [Fact]
    public async Task User_ShouldReceiveForbidden_WhenDeletingTask()
    {
        // Arrange
        using var factory = new TaskBoardWebApplicationFactory();
        using HttpClient adminClient = CreateAuthenticatedClient(factory, "Admin");
        TaskResponse createdTask = Assert.IsType<TaskResponse>(
            await (await adminClient.PostAsJsonAsync(
                "/api/tasks",
                new CreateTaskRequest
                {
                    Title = "Yetki kontrolü",
                    Priority = "Orta"
                })).Content.ReadFromJsonAsync<TaskResponse>());
        using HttpClient userClient = CreateAuthenticatedClient(factory, "User");

        // Act
        HttpResponseMessage response = await userClient.DeleteAsync(
            $"/api/tasks/{createdTask.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.NotNull(await adminClient.GetFromJsonAsync<TaskResponse>(
            $"/api/tasks/{createdTask.Id}"));
    }

    private static HttpClient CreateClient(
        TaskBoardWebApplicationFactory factory)
    {
        return factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    private static HttpClient CreateAuthenticatedClient(
        TaskBoardWebApplicationFactory factory,
        string role)
    {
        HttpClient client = CreateClient(factory);
        client.DefaultRequestHeaders.Add("X-Test-User", "integration-user");
        client.DefaultRequestHeaders.Add("X-Test-Role", role);
        return client;
    }
}
