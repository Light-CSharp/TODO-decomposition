using TODO.Domain;
using TODO.Interfaces;

namespace TODO.Services
{
    /// <summary>
    /// Описывает возможные направления сортировки.
    /// </summary>
    public enum SortDirection : byte
    {
        Ascending = 1,
        Descending = 2,
    }

    /// <summary>
    /// Менеджер задач. Управляет данными и передаёт действия в репозиторий.
    /// </summary>
    /// <param name="repository">Репозиторий с пользовательскими задачами.</param>
    /// <param name="logger">Объект для логирования действий.</param>
    public class UserTaskManager(IRepository<UserTask> repository, ILogger logger)
    {
        private readonly IRepository<UserTask> repository = repository;
        private readonly ILogger logger = logger;

        /// <summary>
        /// Возвращает инкапсулированный список задач.
        /// </summary>
        /// <returns>Инкапсулированный список задач.</returns>
        public IReadOnlyList<UserTask> GetAll() => repository.GetAll();

        /// <summary>
        /// Добавляет задачу в репозиторий.
        /// </summary>
        /// <param name="title">Заголовок задачи.</param>
        /// <param name="description">Описание задачи.</param>
        /// <param name="priority">Приоритет задачи.</param>
        /// <param name="status">Статус задачи.</param>
        public void Add(string title, string? description = default,
                        Priority priority = Priority.Normal, Status status = Status.Created)
        {
            UserTask task = new(title, description, priority, status);
            repository.Add(task);

            logger.Log($"Добавлена задача: {task.Title}", LogLevel.Information);
        }

        /// <summary>
        /// Удаляет задачу из репозитория.
        /// </summary>
        /// <param name="index">Индекс задачи.</param>
        public void Remove(int index)
        {
            UserTask? task = FindByIndex(index);
            if (task is null)
            {
                return;
            }

            repository.Remove(index);

            logger.Log($"Удалена задача: {task.Title}", LogLevel.Information);
        }

        /// <summary>
        /// Находит и возвращает задачу из репозитория.
        /// </summary>
        /// <param name="index">Индекс задачи.</param>
        /// <returns>Задача из репозитория.</returns>
        public UserTask? FindByIndex(int index) => repository.FindByIndex(index);

        /// <summary>
        /// Изменяет данные объекта задачи.
        /// </summary>
        /// <param name="task">Объект задачи для изменения.</param>
        /// <param name="title">Заголовок задачи.</param>
        /// <param name="description">Описание задачи.</param>
        /// <param name="priority">Приоритет задачи.</param>
        /// <param name="status">Статус задачи.</param>
        public void Change(UserTask task, string title, string? description = null,
                           Priority priority = Priority.Normal, Status status = Status.Created)
        {
            task.Change(title, description, priority, status);

            logger.Log($"Изменена задача: {task.Title}", LogLevel.Information);
        }

        /// <summary>
        /// Возвращает последовательность задач, отфильтрованной по условию.
        /// </summary>
        /// <param name="predicate">Предикат.</param>
        /// <returns>Последовательность задач.</returns>
        public IEnumerable<UserTask> GetFilteredTasks(Func<UserTask, bool> predicate)
                                                      => GetAll().Where(predicate);

        /// <summary>
        /// Возвращает инкапсулированный список задач, сортированный по ключу.
        /// </summary>
        /// <typeparam name="TKey">Ключ, по которому происходит сортировка.</typeparam>
        /// <param name="selector">Функция, по которой определяется ключ для сортировки.</param>
        /// <param name="sort">Направление сортировки.</param>
        /// <returns>Инкапсулированный список задач.</returns>
        public IReadOnlyList<UserTask> GetSortedTasks<TKey>(Func<UserTask, TKey> selector, SortDirection sort)
        {
            IReadOnlyList<UserTask> tasks = GetAll();
            return [.. sort == SortDirection.Ascending ? tasks.OrderBy(selector) : tasks.OrderByDescending(selector)];
        }
    }
}