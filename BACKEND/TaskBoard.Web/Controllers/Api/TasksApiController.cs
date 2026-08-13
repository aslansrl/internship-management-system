using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskBoard.Web.Dtos;
using TaskBoard.Web.Services;

namespace TaskBoard.Web.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/tasks")]
public class TasksApiController(ITaskService taskService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(TaskPageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskPageResponse>> GetAll(
        [FromQuery] TaskQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await taskService.GetAllAsync(query, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        TaskResponse? task = await taskService.GetByIdAsync(id, cancellationToken);

        return task is null
            ? TaskNotFound(id)
            : Ok(task);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskResponse>> Create(
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        TaskResponse response = await taskService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = response.Id },
            response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> Update(
        int id,
        UpdateTaskRequest request,
        CancellationToken cancellationToken)
    {
        TaskResponse? task = await taskService.UpdateAsync(
            id,
            request,
            cancellationToken);

        return task is null
            ? TaskNotFound(id)
            : Ok(task);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> UpdateStatus(
        int id,
        UpdateTaskStatusRequest request,
        CancellationToken cancellationToken)
    {
        TaskResponse? task = await taskService.UpdateStatusAsync(
            id,
            request,
            cancellationToken);

        return task is null
            ? TaskNotFound(id)
            : Ok(task);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        bool deleted = await taskService.DeleteAsync(id, cancellationToken);

        return deleted
            ? NoContent()
            : TaskNotFound(id);
    }

    private NotFoundObjectResult TaskNotFound(int id)
    {
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Görev bulunamadı.",
            Detail = $"{id} numaralı görev bulunamadı.",
            Instance = HttpContext.Request.Path
        };
        problemDetails.Extensions["traceId"] = HttpContext.TraceIdentifier;

        return NotFound(problemDetails);
    }
}
