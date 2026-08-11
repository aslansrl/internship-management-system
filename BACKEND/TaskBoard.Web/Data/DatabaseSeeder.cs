using Microsoft.EntityFrameworkCore;
using TaskBoard.Web.Models;

namespace TaskBoard.Web.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        TaskBoardDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        if (await dbContext.TaskItems.AnyAsync(cancellationToken))
        {
            return;
        }

        TaskItem[] sampleTasks =
        [
            new()
            {
                Title = "Staj raporu arayüzünü düzenle",
                Description = "Rapor formunun masaüstü ve mobil görünümünü iyileştir.",
                Priority = "Yüksek",
                Status = "Devam Ediyor",
                DueDate = new DateTime(2026, 8, 14),
                CreatedAt = new DateTime(2026, 7, 18, 0, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Title = "API taslağını hazırla",
                Description = "Görev işlemleri için kullanılacak endpoint listesini çıkar.",
                Priority = "Orta",
                Status = "Açık",
                DueDate = new DateTime(2026, 8, 18),
                CreatedAt = new DateTime(2026, 7, 19, 0, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Title = "MVC klasör yapısını oluştur",
                Description = "Controller, model ve view dosyalarını sorumluluklarına göre ayır.",
                Priority = "Düşük",
                Status = "Tamamlandı",
                DueDate = new DateTime(2026, 8, 7),
                CreatedAt = new DateTime(2026, 7, 20, 0, 0, 0, DateTimeKind.Utc)
            }
        ];

        await dbContext.TaskItems.AddRangeAsync(sampleTasks, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
