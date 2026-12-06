using TODO.TasksService.Interfaces;

namespace TODO.TasksService.Tests.TestDoubles
{
    /// <summary>
    /// Логгер для тестов: запоминает все сообщения вместо записи в файл.
    /// </summary>
    public class RecordingLogger : ILogger
    {
        public List<(string Message, LogLevel Level)> Entries { get; } = [];

        public void Log(string message, LogLevel level) => Entries.Add((message, level));
    }
}
