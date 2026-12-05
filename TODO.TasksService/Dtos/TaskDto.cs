using TODO.TasksService.Domain;

namespace TODO.TasksService.Dtos
{
    /// <summary>
    /// Запись, описывающая данные задачи.
    /// </summary>
    /// <param name="Id">Идентификатор задачи.</param>
    /// <param name="Title">Наименование задачи.</param>
    /// <param name="Description">Описание задачи.</param>
    /// <param name="Priority">Приоритет задачи.</param>
    /// <param name="Status">Статус задачи.</param>
    public record TaskDto(Guid Id, string Title, string? Description, Priority Priority, Status Status)
    {
        /// <summary>
        /// Возвращает данные поступившей задачи.
        /// </summary>
        /// <param name="task">Задач</param>
        /// <returns>Запись типа <see cref="TaskDto"/>.</returns>
        public static TaskDto From(UserTask task)
                              => new(task.Id, task.Title, task.Description, task.Priority, task.Status);
    }
}