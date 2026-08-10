using TaskBoard.Web.Dtos;

namespace TaskBoard.Web.Services;

public interface ITaskService
{
    Task<TaskPageResponse> GetAllAsync(
        TaskQuery query,
        CancellationToken cancellationToken = default);

    Task<TaskResponse?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<TaskResponse> CreateAsync(
        CreateTaskRequest request,
        CancellationToken cancellationToken = default);

    Task<TaskResponse?> UpdateAsync(
        int id,
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default);

    Task<TaskResponse?> UpdateStatusAsync(
        int id,
        UpdateTaskStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}
