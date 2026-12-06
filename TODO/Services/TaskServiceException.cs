namespace TODO.Services
{
    /// <summary>
    /// Ошибка при обращении к сервису задач.
    /// </summary>
    public class TaskServiceException : Exception
    {
        public TaskServiceException(string message) : base(message) { }
        public TaskServiceException(string message, Exception innerException) : base(message, innerException) { }
    }
}