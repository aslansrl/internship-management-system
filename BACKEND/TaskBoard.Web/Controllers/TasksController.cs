using Microsoft.AspNetCore.Mvc;
using TaskBoard.Web.Models;
using TaskBoard.Web.ViewModels;

namespace TaskBoard.Web.Controllers;

public class TasksController : Controller
{
    private static readonly object TaskLock = new();

    private static readonly List<TaskItem> Tasks =
    [
        new()
        {
            Id = 1,
            Title = "Staj raporu arayüzünü düzenle",
            Description = "Rapor formunun masaüstü ve mobil görünümünü iyileştir.",
            Priority = "Yüksek",
            Status = "Devam Ediyor",
            CreatedAt = new DateTime(2026, 7, 18)
        },
        new()
        {
            Id = 2,
            Title = "API taslağını hazırla",
            Description = "Görev işlemleri için kullanılacak endpoint listesini çıkar.",
            Priority = "Orta",
            Status = "Açık",
            CreatedAt = new DateTime(2026, 7, 19)
        },
        new()
        {
            Id = 3,
            Title = "MVC klasör yapısını oluştur",
            Description = "Controller, model ve view dosyalarını sorumluluklarına göre ayır.",
            Priority = "Düşük",
            Status = "Tamamlandı",
            CreatedAt = new DateTime(2026, 7, 20)
        }
    ];

    public IActionResult Index(bool showEmpty = false)
    {
        IReadOnlyList<TaskItem> tasks;

        lock (TaskLock)
        {
            tasks = showEmpty
                ? []
                : Tasks
                    .OrderByDescending(task => task.Id)
                    .ToList();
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
    public IActionResult Create(CreateTaskViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        TaskItem task;

        lock (TaskLock)
        {
            task = new TaskItem
            {
                Id = Tasks.Count == 0 ? 1 : Tasks.Max(item => item.Id) + 1,
                Title = model.Title.Trim(),
                Description = model.Description?.Trim() ?? string.Empty,
                Priority = model.Priority,
                Status = "Açık",
                CreatedAt = DateTime.Now
            };

            Tasks.Add(task);
        }

        TempData["SuccessMessage"] = $"“{task.Title}” görevi başarıyla eklendi.";

        return RedirectToAction(nameof(Index));
    }
}
