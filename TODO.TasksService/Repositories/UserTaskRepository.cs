using TODO.TasksService.Domain;
using TODO.TasksService.Interfaces;

namespace TODO.TasksService.Repositories
{
    /// <summary>
    /// Репозиторий пользовательских задач, реализующий контракт интерфейса репозитория.
    /// </summary>
    public class UserTaskRepository : IRepository<UserTask>
    {
        private readonly List<UserTask> tasks = [];
        private readonly Lock sync = new();

        /// <summary>
        /// Возвращает инкапсулированный доступ к списку задач.
        /// </summary>
        /// <returns>Инкапсулированный список задач.</returns>
        public IReadOnlyList<UserTask> GetAll()
        {
            lock (sync)
            {
                return [.. tasks];
            }
        }

        /// <summary>
        /// Добавляет задачу в список.
        /// </summary>
        /// <param name="task">Пользовательская задача.</param>
        public void Add(UserTask task)
        {
            lock (sync)
            {
                tasks.Add(task);
            }
        }

        /// <summary>
        /// Удаляет задачу из репозитория.
        /// </summary>
        /// <param name="id">Идентификатор сущности в репозитории.</param>
        /// <returns>Логическое значение: удалена ли задача с этим <see cref="Guid"/>.</returns>
        public bool Remove(Guid id)
        {
            lock (sync)
            {
                return tasks.RemoveAll(task => task.Id == id) > 0;
            }
        }

        /// <summary>
        /// Находит и возвращает задачу из репозитория.
        /// </summary>
        /// <param name="id">Идентификатор сущности в репозитории.</param>
        /// <returns>Задача из репозитория.</returns>
        public UserTask? FindById(Guid id)
        {
            lock (sync)
            {
                return tasks.Find(task => task.Id == id);
            }
        }
    }
}