using System.Text;
using TaskBoard.ConsoleApp.Models;
using TaskBoard.ConsoleApp.Services;
using TaskItemStatus = TaskBoard.ConsoleApp.Models.TaskStatus;

namespace TaskBoard.ConsoleApp;

internal static class Program
{
    private static readonly TaskService TaskService = new();
    private static bool _isRunning = true;

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        ShowWelcomeMessage();

        while (_isRunning)
        {
            ShowMenu();
            string? choice = Console.ReadLine();

            if (choice is null)
            {
                Console.WriteLine("Girdi akışı sonlandırıldı.");
                break;
            }

            HandleMenuChoice(choice.Trim());
        }
    }

    private static void ShowWelcomeMessage()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("       TASKBOARD CONSOLE");
        Console.WriteLine("====================================");
        Console.WriteLine("OOP ve LINQ tabanlı görev yönetim uygulaması.");
    }

    private static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1 - Tüm Görevleri Listele");
        Console.WriteLine("2 - Yeni Görev Ekle");
        Console.WriteLine("3 - Açık Görevleri Listele");
        Console.WriteLine("4 - Görevi Tamamla");
        Console.WriteLine("0 - Çıkış");
        Console.Write("Seçiminiz: ");
    }

    private static void HandleMenuChoice(string choice)
    {
        switch (choice)
        {
            case "1":
                DisplayTasks(TaskService.GetAll(), "TÜM GÖREVLER");
                break;
            case "2":
                AddTask();
                break;
            case "3":
                DisplayTasks(TaskService.GetByStatus(TaskItemStatus.Open), "AÇIK GÖREVLER");
                break;
            case "4":
                MarkTaskAsDone();
                break;
            case "0":
                _isRunning = false;
                Console.WriteLine("Uygulamadan çıkılıyor. Görüşmek üzere!");
                break;
            default:
                Console.WriteLine("Hatalı seçim! Lütfen 0 ile 4 arasında geçerli bir değer girin.");
                break;
        }
    }

    private static void AddTask()
    {
        Console.Write("Görev başlığı: ");
        string? title = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Görev başlığı boş bırakılamaz. Görev eklenmedi.");
            return;
        }

        string? priority = ReadPriority();

        if (priority is null)
        {
            Console.WriteLine("Öncelik bilgisi alınamadı. Görev eklenmedi.");
            return;
        }

        bool isAdded = TaskService.Add(title, priority, out string message);
        Console.WriteLine(message);

        if (isAdded)
        {
            Console.WriteLine($"Toplam görev sayısı: {TaskService.Count()}");
        }
    }

    private static string? ReadPriority()
    {
        while (true)
        {
            Console.Write("Öncelik (1-Düşük, 2-Orta, 3-Yüksek): ");
            string? input = Console.ReadLine();

            if (input is null)
            {
                return null;
            }

            string? priority = input.Trim().ToLowerInvariant() switch
            {
                "1" or "düşük" => "Düşük",
                "2" or "orta" => "Orta",
                "3" or "yüksek" => "Yüksek",
                _ => null
            };

            if (priority is not null)
            {
                return priority;
            }

            Console.WriteLine("Geçersiz öncelik! Lütfen 1, 2 veya 3 girin.");
        }
    }

    private static void MarkTaskAsDone()
    {
        Console.Write("Tamamlanacak görev numarası: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int taskId) || taskId <= 0)
        {
            Console.WriteLine("Geçersiz görev numarası.");
            return;
        }

        TaskService.MarkAsDone(taskId, out string message);
        Console.WriteLine(message);
    }

    private static void DisplayTasks(IReadOnlyList<TaskItem> tasks, string heading)
    {
        Console.WriteLine();
        Console.WriteLine($"--- {heading} ---");

        if (tasks.Count == 0)
        {
            Console.WriteLine("Gösterilecek görev bulunamadı.");
            return;
        }

        foreach (TaskItem task in tasks)
        {
            string completedText = task.CompletedAt.HasValue
                ? $" | Tamamlandı: {task.CompletedAt:dd.MM.yyyy HH:mm}"
                : string.Empty;

            Console.WriteLine(
                $"{task.Id}. {task.Title} | Öncelik: {task.Priority} | " +
                $"Durum: {GetStatusLabel(task.Status)}{completedText}");
        }

        Console.WriteLine($"Gösterilen görev sayısı: {tasks.Count}");
    }

    private static string GetStatusLabel(TaskItemStatus status)
    {
        return status switch
        {
            TaskItemStatus.Open => "Açık",
            TaskItemStatus.InProgress => "Devam Ediyor",
            TaskItemStatus.Done => "Tamamlandı",
            _ => "Bilinmiyor"
        };
    }
}
