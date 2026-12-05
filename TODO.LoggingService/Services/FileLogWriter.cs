namespace TODO.LoggingService.Services
{
    /// <summary>
    /// Сервис для потокобезопасной записи логов в файл в каталоге приложения.
    /// </summary>
    public class FileLogWriter
    {
        private readonly string filePath;
        private readonly Lock sync = new();

        public FileLogWriter()
        {
            filePath = Path.Combine(AppContext.BaseDirectory, "Logs", "service.log");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        }

        /// <summary>
        /// Записывает одну строку лога в конец файла.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="level">Уровень важности сообщения.</param>
        public void Write(string message, LogLevel level)
        {
            string line = $"[{DateTimeOffset.Now}] [{level}] {message}{Environment.NewLine}";

            // Захватываем блокировку во избежание параллельной записи.
            lock (sync)
            {
                File.AppendAllText(filePath, line);
            }
        }
    }
}