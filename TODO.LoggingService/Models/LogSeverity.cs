namespace TODO.LoggingService.Models
{
    /// <summary>
    /// Описывает уровни важности логов.
    /// </summary>
    public enum LogSeverity : byte
    {
        Information = 1,
        Warning = 2,
        Error = 3,
        Debug = 4
    }
}