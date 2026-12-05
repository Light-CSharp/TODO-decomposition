using TODO.TasksService.Domain;
using TODO.TasksService.Interfaces;

namespace TODO.TasksService.Services
{
    /// <summary>
    /// Описывает возможные направления сортировки.
    /// </summary>
    public enum SortDirection : byte
    {
        Ascending = 1,
        Descending = 2
    }

    /// <summary>
    /// Описывает возможные значения для сортировки.
    /// </summary>
    public enum SortField : byte
    {
        Title = 1,
        Priority = 2,
        Status = 3
    }

    /// <summary>
    /// Менеджер задач. Управляет данными и передаёт действия в репозиторий.
    /// </summary>
    /// <param name="repository">Репозиторий с пользовательскими задачами.</param>
    /// <param name="logger">Объект для логирования действий.</param>
    public class UserTaskManager(IRepository<UserTask> repository, ILogger logger)
    {
        /// <summary>
        /// Возвращает инкапсулированный и отсортированный список задач.
        /// </summary>
        /// <param name="priority">Приоритет задачи.</param>
        /// <param name="status">Статус задачи.</param>
        /// <param name="sortBy">Ключ сортировки.</param>
        /// <param name="direction">Направление сортировки.</param>
        /// <returns>Сортированный по ключу список задач.</returns>
        public IReadOnlyList<UserTask> Get(Priority? priority, Status? status,
                                           SortField? sortBy, SortDirection direction)
        {
            IEnumerable<UserTask> tasks = repository.GetAll();

            if (priority is not null)
            {
                tasks = tasks.Where(task => task.Priority == priority);
            }

            if (status is not null)
            {
                tasks = tasks.Where(task => task.Status == status);
            }

            tasks = sortBy switch
            {
                SortField.Title => Sort(tasks, task => task.Title, direction),
                SortField.Priority => Sort(tasks, task => task.Priority, direction),
                SortField.Status => Sort(tasks, task => task.Status, direction),
                _ => tasks
            };

            return [.. tasks];
        }

        /// <summary>
        /// Находит и возвращает задачу из репозитория.
        /// </summary>
        /// <param name="index">Индекс задачи.</param>
        /// <returns>Задача из репозитория.</returns>
        public UserTask? FindById(Guid id) => repository.FindById(id);

        /// <summary>
        /// Добавляет задачу в репозиторий.
        /// </summary>
        /// <param name="title">Заголовок задачи.</param>
        /// <param name="description">Описание задачи.</param>
        /// <param name="priority">Приоритет задачи.</param>
        /// <param name="status">Статус задачи.</param>
        /// <returns>Объект задачи.</returns>
        public UserTask Add(string title, string? description, Priority priority, Status status)
        {
            UserTask task = new(title, description, priority, status);
            repository.Add(task);

            logger.Log($"Добавлена задача: {task.Title}", LogLevel.Information);
            return task;
        }

        /// <summary>
        /// Изменяет данные объекта задачи.
        /// </summary>
        /// <param name="id">Идентификатор задачи.</param>
        /// <param name="title">Заголовок задачи.</param>
        /// <param name="description">Описание задачи.</param>
        /// <param name="priority">Приоритет задачи.</param>
        /// <param name="status">Статус задачи.</param>
        public UserTask? Update(Guid id, string title, string? description, Priority priority, Status status)
        {
            UserTask? task = repository.FindById(id);
            if (task is null)
            {
                return null;
            }

            task.Change(title, description, priority, status);

            logger.Log($"Изменена задача: {task.Title}", LogLevel.Information);
            return task;
        }

        /// <summary>
        /// Удаляет задачу из репозитория.
        /// </summary>
        /// <param name="id">Идентификатор задачи.</param>
        /// <returns>Логическое значение: удалена ли задача с этим <see cref="Guid"/>.</returns>
        public bool Remove(Guid id)
        {
            UserTask? task = repository.FindById(id);
            if (task is null || !repository.Remove(id))
            {
                return false;
            }

            logger.Log($"Удалена задача: {task.Title}", LogLevel.Information);
            return true;
        }

        /// <summary>
        /// Возвращает последовательность задач, сортированный по ключу.
        /// </summary>
        /// <typeparam name="TKey">Ключ, по которому происходит сортировка.</typeparam>
        /// <param name="selector">Функция, по которой определяется ключ для сортировки.</param>
        /// <param name="direction">Направление сортировки.</param>
        /// <returns>Последовательность задач, отсортированная по ключу с направлением сортировки.</returns>
        private static IEnumerable<UserTask> Sort<TKey>(IEnumerable<UserTask> tasks, Func<UserTask, TKey> selector, SortDirection direction)
                                             => direction == SortDirection.Descending ? tasks.OrderByDescending(selector) : tasks.OrderBy(selector);
    }
}