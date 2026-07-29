using Microsoft.AspNetCore.Mvc;
using TaskBoard.Web.Dtos;
using TaskBoard.Web.Models;
using TaskBoard.Web.Services;

namespace TaskBoard.Web.Controllers.Api;

[ApiController]
[Route("api/tasks")]
public class TasksApiController(TaskStore taskStore) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskResponse>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<TaskResponse>> GetAll()
    {
        List<TaskResponse> tasks = taskStore
            .GetAll()
            .Select(TaskResponse.FromModel)
            .ToList();

        return Ok(tasks);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<TaskResponse> Create(CreateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            ModelState.AddModelError(nameof(request.Title), "Başlık zorunludur.");
            return ValidationProblem(ModelState);
        }

        TaskItem task = taskStore.Create(
            request.Title,
            request.Priority,
            request.Description);

        TaskResponse response = TaskResponse.FromModel(task);
        return Created($"/api/tasks/{task.Id}", response);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TaskResponse> UpdateStatus(
        int id,
        UpdateTaskStatusRequest request)
    {
        TaskItem? task = taskStore.UpdateStatus(id, request.Status);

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
