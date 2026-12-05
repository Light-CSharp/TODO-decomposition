using System.ComponentModel.DataAnnotations;

namespace TODO.LoggingService.Models
{
    /// <summary>
    /// Модель запроса на запись лога.
    /// </summary>
    public class LogRequest
    {
        /// <summary>
        /// Текст сообщения лога. Обязательное поле.
        /// </summary>
        [Required]
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Уровень важности лога. По умолчанию: <see cref="LogSeverity.Information"/>.
        /// </summary>
        public LogSeverity Level { get; set; } = LogSeverity.Information;
    }
}
