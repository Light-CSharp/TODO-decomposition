using TODO.Domain;
using TODO.Interfaces;

namespace TODO.Repositories
{
    /// <summary>
    /// Репозиторий пользовательских задач, реализующий контракт интерфейса репозитория.
    /// </summary>
    public class UserTaskRepository : IRepository<UserTask>
    {
        private readonly List<UserTask> tasks = [];

        /// <summary>
        /// Возвращает инкапсулированный доступ к списку задач.
        /// </summary>
        /// <returns>Инкапсулированный список задач.</returns>
        public IReadOnlyList<UserTask> GetAll() => tasks;

        /// <summary>
        /// Добавляет задачу в список.
        /// </summary>
        /// <param name="task">Пользовательская задача.</param>
        public void Add(UserTask task) => tasks.Add(task);

        /// <summary>
        /// Удаляет задачу из репозитория.
        /// </summary>
        /// <param name="index">Индекс сущности в репозитории.</param>
        public void Remove(int index)
        {
            if (tasks.Count is 0)
            {
                return;
            }

            if (index < 0 || index >= tasks.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            tasks.RemoveAt(index);
        }

        /// <summary>
        /// Находит и возвращает задачу из репозитория.
        /// </summary>
        /// <param name="index">Индекс сущности в репозитории.</param>
        /// <returns>Задача из репозитория.</returns>
        public UserTask? FindByIndex(int index)
        {
            if (index < 0 || index >= tasks.Count)
            {
                return null;
            }

            return tasks[index];
        }
    }
}