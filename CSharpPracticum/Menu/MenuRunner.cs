using System;
using System.Collections.Generic;
using System.Text;
using CSharpPracticum.Common;
using CSharpPracticum.Tasks.Level1;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace CSharpPracticum.Menu
{
    public class MenuRunner
    {
        private readonly List<ITask> _level1Tasks;

        public MenuRunner()
        {
            _level1Tasks = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(ITask).IsAssignableFrom(t)
                            && !t.IsInterface
                            && !t.IsAbstract
                            && t.Namespace == "CSharpPracticum.Tasks.Level1")
                .Select(t => (ITask)Activator.CreateInstance(t)!)
                .OrderBy(t =>
                {
                    var attr = t.GetType().GetCustomAttribute<TaskInfoAttribute>();
                    return attr?.Number ?? int.MaxValue;
                })
                .ToList();
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Практикум по C# ===");
                Console.WriteLine("1. Уровень 1 — Базовый (задания 1–15)");
                Console.WriteLine("2. Уровень 2 — Средний (задания 16–35)");
                Console.WriteLine("3. Уровень 3 — Продвинутый (задания 36–50)");
                Console.WriteLine("4. Выход");
                Console.Write("\nВыберите уровень: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        RunLevel1Menu();
                        break;
                    case "2":
                    case "3":
                        Console.WriteLine("Уровень пока не реализован.");
                        Pause();
                        break;
                    case "4":
                    case "0":
                    case "q":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        Pause();
                        break;
                }
            }
        }

        private void RunLevel1Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Уровень 1: Базовый ---");
                for (int i = 0; i < _level1Tasks.Count; i++)
                    Console.WriteLine($"{i + 1}. {_level1Tasks[i].Title}");
                Console.WriteLine($"{_level1Tasks.Count + 1}. Назад");
                Console.Write("\nВыберите задание: ");

                string? input = Console.ReadLine();
                if (int.TryParse(input, out int num))
                {
                    if (num >= 1 && num <= _level1Tasks.Count)
                    {
                        RunTask(_level1Tasks[num - 1]);
                        continue;
                    }
                    if (num == _level1Tasks.Count + 1)
                        return;
                }
                Console.WriteLine("Неверный выбор.");
                Pause();
            }
        }

        private void RunTask(ITask task)
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine(task.Title);
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("Описание:");
            Console.WriteLine("  " + task.Description);
            Console.WriteLine("\nТребования:");
            foreach (var req in task.Requirements)
                Console.WriteLine("  - " + req);
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("[запуск решения...]\n");

            try
            {
                task.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка выполнения: {ex.Message}");
            }

            Console.WriteLine("\nНажмите Enter для возврата в меню...");
            Console.ReadLine();
        }

        private static void Pause()
        {
            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }
    }
}