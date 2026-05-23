using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace BasicTaskHub
{
    public enum Priority {
        Low,
        Medium,
        High
    }


    public enum Status {
        New,
        InProgress,
        Done
    }


    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Priority Priority { get; set; }
        public DateTime Deadline { get; set; }
        public Status Status { get; set; }
        public bool IsNotified { get; set; }
    }


    public static class FileManager<T>
    {
        public static async Task SaveAsync(string path, List<T> data)
        {
            string json = JsonSerializer.Serialize(data);
            using (StreamWriter writer = new StreamWriter(path))
            {
                await writer.WriteAsync(json);
            }
        }

        public static async Task<List<T>> LoadAsync(string path)
        {
            if (File.Exists(path) == false)
            {
                return new List<T>();
            }

            using (StreamReader reader = new StreamReader(path))
            {
                string json = await reader.ReadToEndAsync();
                return JsonSerializer.Deserialize<List<T>>(json);
            }
        }
    }


    public delegate void NotifyDelegate(string message);


    public class DeadlineChecker : IDisposable
    {
        private bool _isRunning = true;
        private List<TaskItem> _tasks;
        private NotifyDelegate _notify;

        public DeadlineChecker(List<TaskItem> tasks, NotifyDelegate notify)
        {
            _tasks = tasks;
            _notify = notify;

            Task.Run(() => CheckLoop());
        }

        private async Task CheckLoop()
        {
            while (_isRunning)
            {
                foreach (TaskItem task in _tasks)
                {
                    if (task.Status != Status.Done && task.Deadline < DateTime.Now && task.IsNotified == false)
                    {
                        task.IsNotified = true;
                        _notify($"\n[ВНИМАНИЕ] Задача '{task.Title}' просрочена! Дедлайн был: {task.Deadline}");
                    }
                }
                await Task.Delay(5000); 
            }
        }

        public void Dispose()
        {
            _isRunning = false;
        }
    }


    class Program
    {
        static List<TaskItem> tasks = new List<TaskItem>();
        static string filePath = "tasks.json";
        static int nextId = 1;

        static async Task Main(string[] args)
        {
            tasks = await FileManager<TaskItem>.LoadAsync(filePath);

            foreach (TaskItem t in tasks)
            {
                if (t.Id >= nextId) nextId = t.Id + 1;
            }

            using (DeadlineChecker checker = new DeadlineChecker(tasks, ShowMessage))
            {
                bool exit = false;
                while (exit == false)
                {
                    Console.WriteLine("\n=== TASK HUB ===");
                    Console.WriteLine("1. Создать задачу");
                    Console.WriteLine("2. Показать задачи");
                    Console.WriteLine("3. Поиск задач");
                    Console.WriteLine("4. Редактировать задачу");
                    Console.WriteLine("5. Удалить задачу");
                    Console.WriteLine("6. Статистика");
                    Console.WriteLine("7. Сохранить и выйти");
                    Console.Write("Выбор: ");

                    string choice = Console.ReadLine();

                    try
                    {
                        if (choice == "1") CreateTask();
                        else if (choice == "2") ShowAllTasks();
                        else if (choice == "3") SearchTasks();
                        else if (choice == "4") EditTask();
                        else if (choice == "5") DeleteTask();
                        else if (choice == "6") ShowStatistics();
                        else if (choice == "7")
                        {
                            await FileManager<TaskItem>.SaveAsync(filePath, tasks);
                            exit = true;
                        }
                        else
                        {
                            Console.WriteLine("Неверный ввод.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Произошла ошибка: {ex.Message}");
                    }
                }
            }
        }

        static void ShowMessage(string msg)
        {
            Console.WriteLine(msg);
        }

        static void CreateTask()
        {
            TaskItem newTask = new TaskItem();
            newTask.Id = nextId;
            nextId++;

            Console.Write("Название: ");
            newTask.Title = Console.ReadLine();

            Console.Write("Описание: ");
            newTask.Description = Console.ReadLine();

            Console.Write("Приоритет (0 - Low, 1 - Medium, 2 - High): ");
            newTask.Priority = (Priority)int.Parse(Console.ReadLine());

            Console.Write("Дедлайн (например 23.05.2026 14:00): ");
            newTask.Deadline = DateTime.ParseExact(
                Console.ReadLine(),
                "dd.MM.yyyy HH:mm",
                CultureInfo.InvariantCulture);

            newTask.Status = Status.New;
            
            tasks.Add(newTask);
            Console.WriteLine("Задача добавлена!");
        }

        static void ShowTasksList(List<TaskItem> listToView)
        {
            if (listToView.Count == 0)
            {
                Console.WriteLine("Задач нет.");
                return;
            }

            foreach (TaskItem task in listToView)
            {
                Console.WriteLine($"[ID: {task.Id}] {task.Title} (Приоритет: {task.Priority}, Статус: {task.Status}) - До: {task.Deadline}");
            }
        }

        static void ShowAllTasks()
        {
            ShowTasksList(tasks);
        }

        static void SearchTasks()
        {
            Console.WriteLine("1. Выполненные задачи\n2. С высоким приоритетом\n3. Поиск по слову");
            string choice = Console.ReadLine();

            List<TaskItem> result = new List<TaskItem>();

            foreach (TaskItem task in tasks)
            {
                if (choice == "1" && task.Status == Status.Done)
                {
                    result.Add(task);
                }
                else if (choice == "2" && task.Priority == Priority.High)
                {
                    result.Add(task);
                }
                else if (choice == "3")
                {
                    Console.Write("Введите слово: ");
                    string word = Console.ReadLine().ToLower();
                    if (task.Title.ToLower().Contains(word))
                    {
                        result.Add(task);
                    }
                    break; 
                }
            }

            Console.WriteLine("\nРезультат поиска:");
            ShowTasksList(result);
        }

        static void EditTask()
        {
            Console.Write("Введите ID задачи для изменения: ");
            int id = int.Parse(Console.ReadLine());

            foreach (TaskItem task in tasks)
            {
                if (task.Id == id)
                {
                    Console.WriteLine("Задача найдена. Введите новые данные (или нажмите Enter чтобы пропустить)");
                    
                    Console.Write($"Название ({task.Title}): ");
                    string title = Console.ReadLine();
                    if (title != "") task.Title = title;

                    Console.Write($"Статус ({task.Status}): 0 - New, 1 - InProgress, 2 - Done: ");
                    string status = Console.ReadLine();
                    if (status != "") task.Status = (Status)int.Parse(status);

                    Console.WriteLine("Изменения сохранены!");
                    return;
                }
            }

            throw new Exception("Задача с таким ID не найдена.");
        }

        static void DeleteTask()
        {
            Console.Write("Введите ID задачи для удаления: ");
            int id = int.Parse(Console.ReadLine());

            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].Id == id)
                {
                    tasks.RemoveAt(i);
                    Console.WriteLine("Задача удалена!");
                    return;
                }
            }

            throw new Exception("Задача с таким ID не найдена.");
        }

        static void ShowStatistics()
        {
            Dictionary<string, int> stats = new Dictionary<string, int>();
            
            stats.Add("Всего задач", tasks.Count);
            stats.Add("Выполнено (Done)", 0);
            stats.Add("В процессе (InProgress)", 0);
            stats.Add("Новые (New)", 0);
            stats.Add("Просроченные", 0);

            foreach (TaskItem task in tasks)
            {
                if (task.Status == Status.Done) stats["Выполнено (Done)"]++;
                if (task.Status == Status.InProgress) stats["В процессе (InProgress)"]++;
                if (task.Status == Status.New) stats["Новые (New)"]++;
                
                if (task.Status != Status.Done && task.Deadline < DateTime.Now)
                {
                    stats["Просроченные"]++;
                }
            }

            Console.WriteLine("--- СТАТИСТИКА ---");
            foreach (var item in stats)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }
        }
    }
}
