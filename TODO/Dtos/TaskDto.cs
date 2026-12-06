using TODO.Domain;

namespace TODO.Dtos
{
    /// <summary>
    /// Описание задачи, которое возвращает сервис задач.
    /// </summary>
    public record TaskDto(Guid Id, string Title, string? Description, Priority Priority, Status Status);
}