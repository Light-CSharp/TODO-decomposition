namespace TODO.TasksService.Domain
{
    /// <summary>
    /// Описывает возможные значения приоритета задачи.
    /// </summary>
    public enum Priority : byte
    {
        Low = 1,
        Normal = 2,
        High = 3
    }

    /// <summary>
    /// Описывает возможные значения статуса задачи.
    /// </summary>
    public enum Status : byte
    {
        Created = 1,
        InProgress = 2,
        Completed = 3
    }

    /// <summary>
    /// Пользовательская задача.
    /// </summary>
    /// <param name="title">Заголовок задачи.</param>
    /// <param name="description">Описание задачи.</param>
    /// <param name="priority">Приоритет задачи.</param>
    /// <param name="status">Статус задачи.</param>
    public class UserTask(string title, string? description = default,
                          Priority priority = Priority.Normal,
                          Status status = Status.Created)
    {
        /// <summary>
        /// Уникальный идентификатор задачи.
        /// </summary>
        public Guid Id { get; } = Guid.NewGuid();

        /// <summary>
        /// Заголовок задачи.
        /// <value>Значение не может быть пустым.</value>
        /// </summary>
        public string Title { get; private set; } = ValidateTitle(title);

        /// <summary>
        /// Описание задачи.
        /// </summary>
        public string? Description { get; private set; } = description;

        /// <summary>
        /// Приоритет задачи.
        /// </summary>
        public Priority Priority { get; private set; } = priority;

        /// <summary>
        /// Статус задачи.
        /// </summary>
        public Status Status { get; private set; } = status;

        /// <summary>
        /// Изменяет данные объекта задачи.
        /// </summary>
        /// <param name="title">Заголовок задачи.</param>
        /// <param name="description">Описание задачи.</param>
        /// <param name="priority">Приоритет задачи.</param>
        /// <param name="status">Статус задачи.</param>
        public void Change(string title, string? description = default,
                           Priority priority = Priority.Normal, Status status = Status.Created)
        {
            Title = ValidateTitle(title);
            Description = description;
            Priority = priority;
            Status = status;
        }

        private static string ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Наименование задачи не может быть пустым.", nameof(title));
            }

            return title;
        }
    }
}