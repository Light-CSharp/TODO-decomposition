using TODO.Services;
using TODO.UI;

namespace TODO.Menus
{
    public class ProcessMenu(TaskServiceClient manager)
    {
        private const byte MinChoice = 1;
        private const byte MaxChoice = 3;

        private readonly TaskServiceClient manager = manager;

        private readonly SortMenu sortTasks = new(manager);
        private readonly FilterMenu filterTasks = new(manager);

        private enum MenuChoice : byte
        {
            Sort = 1,
            Filter = 2,
            Back = 3
        }

        public void Run()
        {
            Console.Clear();

            if (!UserTaskConsoleView.EnsureTasksExist(manager.GetAll()))
            {
                return;
            }

            while (true)
            {
                Menu();

                Console.Write("Введите номер действия: ");
                MenuChoice choice = InputValidator.GetMenuChoice<MenuChoice>(MinChoice, MaxChoice);

                Console.WriteLine();
                switch (choice)
                {
                    case MenuChoice.Sort:
                        sortTasks.Run();
                        break;

                    case MenuChoice.Filter:
                        filterTasks.Run();
                        break;

                    case MenuChoice.Back:
                        Console.Clear();
                        return;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(choice));
                }
            }
        }

        private static void Menu()
        {
            Console.WriteLine("Примечание: каждая операция применяется к исходному списку независимо.");
            Console.WriteLine("Результаты фильтрации/сортировки не используются для последующей фильтрации/сортировки.");

            Console.WriteLine();

            Console.WriteLine("Меню обработки задач: ");
            Console.WriteLine("1. Сортировка задач.");
            Console.WriteLine("2. Фильтрация задач.");
            Console.WriteLine("3. Назад.");

            Console.WriteLine();
        }
    }
}