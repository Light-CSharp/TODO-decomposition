using TODO.TasksService.Interfaces;

namespace TODO.TasksService.Logging
{
    /// <summary>
    /// Файловое логирование. Записывает 
    /// </summary>
    public class FileLogger : ILogger
    {
        private readonly string filePath;

        public FileLogger(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            this.filePath = filePath;

            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        /// <summary>
        /// Производит запись лога сообщения и уровня в текстовый файл.
        /// </summary>
        /// <param name="message">Сообщение для записи.</param>
        /// <param name="level">Уровень лога для записи.</param>
        public void Log(string message, LogLevel level)
        {
            string logMessage = $"[{DateTimeOffset.Now}] [{level}] {message}{Environment.NewLine}";
            File.AppendAllText(filePath, logMessage);
        }
    }
}