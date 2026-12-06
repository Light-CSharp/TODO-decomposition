namespace TODO.Domain
{
    /// <summary>
    /// Описывает возможные значения приоритета задачи.
    /// </summary>
    public enum Priority : byte
    {
        Low = 1,
        Normal = 2,
        High = 3
    }

    /// <summary>
    /// Описывает возможные значения статуса задачи.
    /// </summary>
    public enum Status : byte
    {
        Created = 1,
        InProgress = 2,
        Completed = 3
    }
}