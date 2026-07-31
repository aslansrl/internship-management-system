using Microsoft.AspNetCore.Mvc;
using TaskBoard.Web.Dtos;
using TaskBoard.Web.Models;
using TaskBoard.Web.Services;

namespace TaskBoard.Web.Controllers.Api;

[ApiController]
[Route("api/tasks")]
public class TasksApiController(TaskService taskService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TaskResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        List<TaskResponse> tasks = (await taskService
                .GetAllAsync(cancellationToken))
            .Select(TaskResponse.FromModel)
            .ToList();

        return Ok(tasks);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskResponse>> Create(
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            ModelState.AddModelError(nameof(request.Title), "Başlık zorunludur.");
            return ValidationProblem(ModelState);
        }

        TaskItem task = await taskService.CreateAsync(
            request.Title,
            request.Priority,
            request.Description,
            cancellationToken);

        TaskResponse response = TaskResponse.FromModel(task);
        return Created($"/api/tasks/{task.Id}", response);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> UpdateStatus(
        int id,
        UpdateTaskStatusRequest request,
        CancellationToken cancellationToken)
    {
        TaskItem? task = await taskService.UpdateStatusAsync(
            id,
            request.Status,
            cancellationToken);

        if (task is null)
        {
            return NotFound(new
            {
                message = $"{id} numaralı görev bulunamadı."
            });
        }

        return Ok(TaskResponse.FromModel(task));
    }
}
