using System.ComponentModel.DataAnnotations;
using TODO.TasksService.Domain;

namespace TODO.TasksService.Dtos
{
    /// <summary>
    /// Модель запроса на создание или обновление задачи.
    /// </summary>
    public class TaskRequest
    {
        /// <summary>
        /// Заголовок задачи. Обязательное поле.
        /// </summary>
        [Required]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Необязательное описание задачи.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Приоритет задачи. По умолчанию — <see cref="Priority.Normal"/>.
        /// </summary>
        [EnumDataType(typeof(Priority))]
        public Priority Priority { get; set; } = Priority.Normal;

        /// <summary>
        /// Статус задачи. По умолчанию — <see cref="Status.Created"/>.
        /// </summary>
        [EnumDataType(typeof(Status))]
        public Status Status { get; set; } = Status.Created;
    }
}