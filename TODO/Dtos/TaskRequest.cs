using TODO.Domain;

namespace TODO.Dtos
{
    /// <summary>
    /// Данные задачи, которые клиент отправляет сервису при создании и изменении.
    /// </summary>
    public record TaskRequest(string Title, string? Description, Priority Priority, Status Status);
}