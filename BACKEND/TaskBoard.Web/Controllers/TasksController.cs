using Microsoft.AspNetCore.Mvc;
using TaskBoard.Web.Models;

namespace TaskBoard.Web.Controllers;

public class TasksController : Controller
{
    public IActionResult Index(bool showEmpty = false)
    {
        var tasks = showEmpty
            ? new List<TaskItem>()
            : new List<TaskItem>
            {
                new()
                {
                    Id = 1,
                    Title = "Staj raporu arayüzünü düzenle",
                    Priority = "Yüksek",
                    Status = "Devam Ediyor",
                    CreatedAt = new DateTime(2026, 7, 18)
                },
                new()
                {
                    Id = 2,
                    Title = "API taslağını hazırla",
                    Priority = "Orta",
                    Status = "Açık",
                    CreatedAt = new DateTime(2026, 7, 19)
                },
                new()
                {
                    Id = 3,
                    Title = "MVC klasör yapısını oluştur",
                    Priority = "Düşük",
                    Status = "Tamamlandı",
                    CreatedAt = new DateTime(2026, 7, 20)
                }
            };

        return View(tasks);
    }
}
