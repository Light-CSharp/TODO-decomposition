using Microsoft.AspNetCore.Mvc;
using TODO.LoggingService.Models;
using TODO.LoggingService.Services;

namespace TODO.LoggingService.Controllers
{
    /// <summary>
    /// Контроллер для приёма и записи логов от внешних сервисов.
    /// </summary>
    /// <param name="writer">Компонент, отвечающий за фактическую запись логов в файл.</param>
    [ApiController]
    [Route("api/logs")]
    public class LogsController(FileLogWriter writer) : ControllerBase
    {
        /// <summary>
        /// Принимает новую запись лога и сохраняет её через <see cref="FileLogWriter"/>.
        /// </summary>
        /// <param name="request">Данные лога: сообщение и уровень важности.</param>
        /// <returns>Номер HTTP задачи.</returns>
        [HttpPost]
        public IActionResult Post(LogRequest request)
        {
            if (!Enum.IsDefined(request.Level))
            {
                return BadRequest("Неизвестный уровень лога.");
            }

            writer.Write(request.Message, (LogLevel)request.Level);
            return NoContent();
        }
    }
}