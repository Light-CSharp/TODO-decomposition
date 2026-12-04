using TODO.Domain;

namespace TODO.UI
{
    /// <summary>
    /// Помощник вывода задач, также проверяет наличие задач.
    /// </summary>
    public static class UserTaskConsoleView
    {
        /// <summary>
        /// Выводит нумерованный список пользовательских задач.
        /// </summary>
        /// <param name="tasks">Инкапсулированный список пользовательских задач.</param>
        public static void ShowTasks(IEnumerable<UserTask> tasks)
        {
            if (!tasks.Any())
            {
                EnsureTasksExist([]);
                return;
            }

            Console.Clear();

            Console.WriteLine("Список задач: ");

            int number = default;
            foreach (UserTask task in tasks)
            {
                Console.Write($"{++number}. ");
                ShowTask(task);

                Console.WriteLine();
            }
        }

        /// <summary>
        /// Выводит сведения о пользовательской задаче.
        /// </summary>
        /// <param name="task">Пользовательская задача.</param>
        public static void ShowTask(UserTask task)
        {
            Console.WriteLine($"Наименование: {task.Title}");
            Console.WriteLine($"Описание: {(string.IsNullOrEmpty(task.Description) ? "отсутствует" : task.Description)}");
            Console.WriteLine($"Приоритет задачи: {task.Priority} ({(int)task.Priority})");
            Console.WriteLine($"Статус задачи: {task.Status} ({(int)task.Status})");
        }

        /// <summary>
        /// Проверяет наличие задач в списке.
        /// </summary>
        /// <param name="tasks">Инкапсулированный список пользовательских задач.</param>
        /// <returns>Наличие задач в списке.</returns>
        public static bool EnsureTasksExist(IReadOnlyList<UserTask> tasks)
        {
            if (tasks is [])
            {
                Console.WriteLine("Список задач пуст!");
                Console.WriteLine();

                return false;
            }

            return true;
        }
    }
}