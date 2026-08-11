using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskBoard.Web.Dtos;
using TaskBoard.Web.Services;
using TaskBoard.Web.ViewModels;

namespace TaskBoard.Web.Controllers;

[Authorize]
public class TasksController(ITaskService taskService) : Controller
{
    public async Task<IActionResult> Index(
        bool showEmpty = false,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TaskResponse> tasks;

        if (showEmpty)
        {
            tasks = [];
        }
        else
        {
            TaskPageResponse result = await taskService.GetAllAsync(
                new TaskQuery { PageSize = 20 },
                cancellationToken);
            tasks = result.Items;
        }

        return View(tasks);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateTaskViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateTaskViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        TaskResponse task;

        try
        {
            task = await taskService.CreateAsync(
                new CreateTaskRequest
                {
                    Title = model.Title,
                    Priority = model.Priority,
                    Description = model.Description,
                    DueDate = model.DueDate
                },
                cancellationToken);
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = $"“{task.Title}” görevi başarıyla eklendi.";

        return RedirectToAction(nameof(Index));
    }
}
