using Microsoft.AspNetCore.Mvc;
using TODO.TasksService.Domain;
using TODO.TasksService.Dtos;
using TODO.TasksService.Services;

namespace TODO.TasksService.Controllers
{
    /// <summary>
    /// REST-контроллер для управления задачами пользователя.
    /// </summary>
    /// <param name="manager">Менеджер задач, содержащий бизнес-логику и хранилище.</param>
    [ApiController]
    [Route("api/tasks")]
    public class TasksController(UserTaskManager manager) : ControllerBase
    {
        /// <summary>
        /// Возвращает список задач с необязательной фильтрацией по приоритету и статусу.
        /// </summary>
        /// <param name="priority">Фильтр по приоритету.</param>
        /// <param name="status">Статус по приоритету.</param>
        /// <param name="sortBy">Ключ сортировки по приоритету.</param>
        /// <param name="direction">Направление сортировки.</param>
        /// <returns>Статус HTTP со списком задач в виде <see cref="TaskDto"/>.</returns>
        [HttpGet]
        public ActionResult<IEnumerable<TaskDto>> GetAll([FromQuery] Priority? priority, [FromQuery] Status? status,
                                                         [FromQuery] SortField? sortBy, [FromQuery] SortDirection direction = SortDirection.Ascending)
                                                  => Ok(manager.Get(priority, status, sortBy, direction).Select(TaskDto.From));

        /// <summary>
        /// Возвращает задачу по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор задачи.</param>
        /// <returns>HTTP 200 с найденной задачей либо HTTP 404, если задача не найдена</returns>
        [HttpGet("{id:guid}")]
        public ActionResult<TaskDto> GetById(Guid id)
        {
            UserTask? task = manager.FindById(id);
            return task is null ? NotFound() : TaskDto.From(task);
        }

        /// <summary>
        /// Создаёт новую задачу.
        /// </summary>
        /// <param name="request">Данные новой задачи: заголовок, описание, приоритет и статус.</param>
        /// <returns>HTTP 201 с созданной задачей и заголовком.</returns>
        [HttpPost]
        public ActionResult<TaskDto> Create(TaskRequest request)
        {
            UserTask task = manager.Add(request.Title, request.Description, request.Priority, request.Status);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, TaskDto.From(task));
        }

        /// <summary>
        /// Обновляет существующую задачу по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор обновляемой задачи.</param>
        /// <param name="request">Новые значения полей задачи.</param>
        /// <returns>HTTP 200 с обновлённой задачей либо HTTP 404, если задача не найдена.</returns>
        [HttpPut("{id:guid}")]
        public ActionResult<TaskDto> Update(Guid id, TaskRequest request)
        {
            UserTask? task = manager.Update(id, request.Title, request.Description, request.Priority, request.Status);
            return task is null ? NotFound() : TaskDto.From(task);
        }

        /// <summary>
        /// Удаляет задачу по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор удаляемой задачи.</param>
        /// <returns>HTTP 204 при успешном удалении либо HTTP 404, если задача не найдена.</returns>
        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid id) => manager.Remove(id) ? NoContent() : NotFound();
    }
}