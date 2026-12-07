using TODO.Services;
using TODO.UI;

namespace TODO.Menus
{
    public class SortMenu(TaskServiceClient manager)
    {
        private const byte StartSelection = 1;
        private const byte EndSelection = 4;

        private readonly TaskServiceClient manager = manager;

        private enum MenuChoice : byte
        {
            Title = 1,
            Priority = 2,
            Status = 3,
            Back = 4
        }

        public void Run()
        {
            Console.Clear();

            while (true)
            {
                ChoiceSortDirection();

                Console.Write("Введите направление сортировки: ");
                SortDirection direction = InputValidator.GetEnumOrDefault(SortDirection.Ascending);

                Menu();

                Console.Write("Введите номер действия: ");
                MenuChoice choice = InputValidator.GetMenuChoice<MenuChoice>(StartSelection, EndSelection);

                switch (choice)
                {
                    case MenuChoice.Title:
                        UserTaskConsoleView.ShowTasks(manager.Get(sortBy: SortField.Title, direction: direction));
                        break;

                    case MenuChoice.Priority:
                        UserTaskConsoleView.ShowTasks(manager.Get(sortBy: SortField.Priority, direction: direction));
                        break;

                    case MenuChoice.Status:
                        UserTaskConsoleView.ShowTasks(manager.Get(sortBy: SortField.Status, direction: direction));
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
            Console.Clear();

            Console.WriteLine("Меню сортировки задач: ");
            Console.WriteLine("1. Сортировать по наименованию.");
            Console.WriteLine("2. Сортировать по приоритету.");
            Console.WriteLine("3. Сортировать по статусу.");
            Console.WriteLine("4. Назад.");

            Console.WriteLine();
        }

        private static void ChoiceSortDirection()
        {
            Console.WriteLine("Для выбора значения по умолчанию пропустите его (Enter).");
            Console.WriteLine("Выберите направление сортировки: ");
            Console.WriteLine("1. Сортировать задачи по возрастанию (по умолчанию).");
            Console.WriteLine("2. Сортировать задачи по убыванию.");

            Console.WriteLine();
        }
    }
}