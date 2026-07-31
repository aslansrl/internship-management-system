using Microsoft.AspNetCore.Mvc;
using TaskBoard.Web.Models;
using TaskBoard.Web.Services;
using TaskBoard.Web.ViewModels;

namespace TaskBoard.Web.Controllers;

public class TasksController(TaskService taskService) : Controller
{
    public async Task<IActionResult> Index(
        bool showEmpty = false,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TaskItem> tasks = showEmpty
            ? []
            : await taskService.GetAllAsync(cancellationToken);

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

        TaskItem task = await taskService.CreateAsync(
            model.Title,
            model.Priority,
            model.Description,
            cancellationToken);

        TempData["SuccessMessage"] = $"“{task.Title}” görevi başarıyla eklendi.";

        return RedirectToAction(nameof(Index));
    }
}
