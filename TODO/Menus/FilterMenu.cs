using TODO.Domain;
using TODO.Services;
using TODO.UI;

namespace TODO.Menus
{
    public class FilterMenu(UserTaskManager manager)
    {
        private const byte StartSelection = 1;
        private const byte EndSelection = 7;

        private readonly UserTaskManager manager = manager;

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

                Func<UserTask, bool> predicate = choice switch
                {
                    MenuChoice.LowPriority => x => x.Priority is Priority.Low,
                    MenuChoice.NormalPriority => x => x.Priority is Priority.Normal,
                    MenuChoice.HighPriority => x => x.Priority is Priority.High,

                    MenuChoice.CreatedStatus => x => x.Status is Status.Created,
                    MenuChoice.InProgressStatus => x => x.Status is Status.InProgress,
                    MenuChoice.CompletedStatus => x => x.Status is Status.Completed,

                    _ => throw new ArgumentOutOfRangeException(nameof(choice))
                };

                Console.Clear();
                UserTaskConsoleView.ShowTasks(manager.GetFilteredTasks(predicate));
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