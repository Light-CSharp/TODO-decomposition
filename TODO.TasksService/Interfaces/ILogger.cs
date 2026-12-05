namespace TODO.TasksService.Interfaces
{
    /// <summary>
    /// Описывает возможные значения лога.
    /// </summary>
    public enum LogLevel : byte
    {
        Information = 1,
        Warning = 2,
        Error = 3,
        Debug = 4
    }

    /// <summary>
    /// Интерфейс логирования, описывающий контракт логирования.
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// Производит запись лога сообщения и уровня куда-либо.
        /// </summary>
        /// <param name="message">Сообщение для записи.</param>
        /// <param name="level">Уровень лога для записи.</param>
        void Log(string message, LogLevel level);
    }
}