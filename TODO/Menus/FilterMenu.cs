using TODO.Domain;
using TODO.Dtos;
using TODO.Services;
using TODO.UI;

namespace TODO.Menus
{
    public class FilterMenu(TaskServiceClient manager)
    {
        private const byte StartSelection = 1;
        private const byte EndSelection = 7;

        private readonly TaskServiceClient manager = manager;

        private enum MenuChoice : byte
        {
            LowPriority = 1,
            NormalPriority = 2,
            HighPriority = 3,

            CreatedStatus = 4,
            InProgressStatus = 5,
            CompletedStatus = 6,

            Back = 7
        }

        public void Run()
        {
            Console.Clear();

            while (true)
            {
                Menu();

                Console.Write("Введите номер действия: ");
                MenuChoice choice = InputValidator.GetMenuChoice<MenuChoice>(StartSelection, EndSelection);
                if (choice is MenuChoice.Back)
                {
                    Console.Clear();
                    return;
                }

                IReadOnlyList<TaskDto> tasks = choice switch
                {
                    MenuChoice.LowPriority => manager.Get(priority: Priority.Low),
                    MenuChoice.NormalPriority => manager.Get(priority: Priority.Normal),
                    MenuChoice.HighPriority => manager.Get(priority: Priority.High),

                    MenuChoice.CreatedStatus => manager.Get(status: Status.Created),
                    MenuChoice.InProgressStatus => manager.Get(status: Status.InProgress),
                    MenuChoice.CompletedStatus => manager.Get(status: Status.Completed),

                    _ => throw new ArgumentOutOfRangeException(nameof(choice))
                };

                Console.Clear();
                UserTaskConsoleView.ShowTasks(tasks);
            }
        }

        private static void Menu()
        {
            Console.WriteLine("Меню фильтрации задач:");
            Console.WriteLine("1. Фильтровать по приоритету: низкий.");
            Console.WriteLine("2. Фильтровать по приоритету: средний.");
            Console.WriteLine("3. Фильтровать по приоритету: высокий.");
            Console.WriteLine("4. Фильтровать по статусу: созданный.");
            Console.WriteLine("5. Фильтровать по статусу: в процессе.");
            Console.WriteLine("6. Фильтровать по статусу: завершённый.");
            Console.WriteLine("7. Назад."); 

            Console.WriteLine();
        }
    }
}