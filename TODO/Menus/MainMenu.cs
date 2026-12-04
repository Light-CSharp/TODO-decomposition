using TODO.Domain;
using TODO.Services;
using TODO.UI;

namespace TODO.Menus
{
    public class MainMenu(UserTaskManager manager)
    {
        private const byte StartSelection = 1;
        private const byte EndSelection = 6;

        private readonly UserTaskManager manager = manager;
        private readonly ProcessMenu processTasks = new(manager);

        private enum MenuChoice : byte
        {
            AddTask = 1,
            ChangeTask = 2,
            DeleteTask = 3,
            ShowTasks = 4,
            ProcessTasks = 5,
            Exit = 6
        }

        public void Run()
        {
            while (true)
            {
                Menu();

                Console.Write("Введите номер действия: ");
                MenuChoice choice = InputValidator.GetMenuChoice<MenuChoice>(StartSelection, EndSelection);

                Console.WriteLine();
                switch (choice)
                {
                    case MenuChoice.AddTask:
                        AddTask();
                        break;

                    case MenuChoice.ChangeTask:
                        ChangeTask();
                        break;

                    case MenuChoice.DeleteTask:
                        DeleteTask();
                        break;

                    case MenuChoice.ShowTasks:
                        UserTaskConsoleView.ShowTasks(manager.GetAll());
                        break;

                    case MenuChoice.ProcessTasks:
                        processTasks.Run();
                        break;

                    case MenuChoice.Exit:
                        return;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(choice));
                }
            }
        }

        private static void Menu()
        {
            Console.WriteLine("Главное меню:");
            Console.WriteLine("1. Добавить задачу.");
            Console.WriteLine("2. Изменить задачу.");
            Console.WriteLine("3. Удалить задачу.");
            Console.WriteLine("4. Показать задачи.");
            Console.WriteLine("5. Обработка списка задач.");
            Console.WriteLine("6. Выход.");

            Console.WriteLine();
        }

        private void AddTask()
        {
            Console.WriteLine("Для выбора значения по умолчанию пропустите его (Enter).");

            Console.Write("Введите наименование задачи (не может быть пустой): ");
            string title = InputValidator.GetTitle();

            Console.Write("Введите описание задачи: ");
            string? description = Console.ReadLine();

            Console.Write("Введите приоритет задачи (1 - низкий, 2 - средний (по умолчанию), 3 - высокий): ");
            Priority priority = InputValidator.GetEnumOrDefault(Priority.Normal);

            Console.Write("Введите статус задачи (1 - создана (по умолчанию), 2 - в процессе, 3 - сделана): ");
            Status status = InputValidator.GetEnumOrDefault(Status.Created);

            manager.Add(title, description, priority, status);

            IReadOnlyList<UserTask> tasks = manager.GetAll();
            int taskNumber = tasks.Count;

            TaskAdded(tasks[taskNumber - 1], taskNumber);
        }

        private static void TaskAdded(UserTask task, int taskNumber)
        {
            Console.Clear();

            Console.WriteLine("Задача успешно добавлена!");
            Console.WriteLine();

            Console.WriteLine($"Номер задачи: {taskNumber}");
            UserTaskConsoleView.ShowTask(task);

            Console.WriteLine();
        }

        private void ChangeTask()
        {
            UserTask task = SelectTask();
            Console.Clear();

            Console.WriteLine("Выбранная задача: ");
            UserTaskConsoleView.ShowTask(task);

            Console.WriteLine();

            Console.WriteLine("Для неизменности значения пропустите его (Enter)");

            Console.Write("Введите новое наименование задачи (не может быть пустой): ");
            string title = InputValidator.GetStringOrDefault(task.Title)!;

            Console.Write("Введите новое описание задачи: ");
            string? description = InputValidator.GetStringOrDefault(task.Description);

            Console.Write("Введите новый приоритет задачи (1 - низкий, 2 - средний, 3 - высокий): ");
            Priority priority = InputValidator.GetEnumOrDefault(task.Priority);

            Console.Write("Введите новый статус задачи (1 - создана, 2 - в процессе, 3 - сделана): ");
            Status status = InputValidator.GetEnumOrDefault(task.Status);

            manager.Change(task, title, description, priority, status);
            TaskChanged(task);
        }

        private static void TaskChanged(UserTask task)
        {
            Console.Clear();

            Console.WriteLine("Задача успешно изменена!");
            Console.WriteLine();

            Console.WriteLine($"Задача имеет следующие свойства: ");
            UserTaskConsoleView.ShowTask(task);

            Console.WriteLine();
        }

        private void DeleteTask()
        {
            IReadOnlyList<UserTask> tasks = manager.GetAll();
            UserTaskConsoleView.ShowTasks(tasks);

            Console.Write("Выберите номер задачи для удаления: ");
            int index = InputValidator.GetIndex(tasks);

            Console.WriteLine();

            Console.WriteLine("Выбранная задача: ");
            UserTaskConsoleView.ShowTask(manager.FindByIndex(index)!);

            Console.WriteLine();

            Console.Write("Вы уверены, что хотите удалить её? (Д/Y):");
            if (InputValidator.IsAgreement())
            {
                manager.Remove(index);
                TaskDeleted();
            }
            else
            {
                CancelledDeletion();
            }
        }

        private static void TaskDeleted()
        {
            Console.Clear();

            Console.WriteLine("Задача успешно удалена!");
            Console.WriteLine();
        }

        private static void CancelledDeletion()
        {
            Console.Clear();

            Console.WriteLine("Удаление было отменено!");
            Console.WriteLine();
        }

        private UserTask SelectTask()
        {
            IReadOnlyList<UserTask> tasks = manager.GetAll();
            UserTaskConsoleView.ShowTasks(tasks);

            Console.Write("Выберите номер задачи: ");
            return manager.FindByIndex(InputValidator.GetIndex(tasks))!;
        }
    }
}