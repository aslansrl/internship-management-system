using Microsoft.AspNetCore.Mvc;
using TaskBoard.Web.Models;
using TaskBoard.Web.Services;
using TaskBoard.Web.ViewModels;

namespace TaskBoard.Web.Controllers;

public class TasksController(TaskStore taskStore) : Controller
{
    public IActionResult Index(bool showEmpty = false)
    {
        IReadOnlyList<TaskItem> tasks = showEmpty
            ? []
            : taskStore.GetAll();

        return View(tasks);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateTaskViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateTaskViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        TaskItem task = taskStore.Create(
            model.Title,
            model.Priority,
            model.Description);

        TempData["SuccessMessage"] = $"“{task.Title}” görevi başarıyla eklendi.";

        return RedirectToAction(nameof(Index));
    }
}
