using System.Net.Http.Json;
using TODO.Interfaces;

namespace TODO.Logging
{
    /// <summary>
    /// Реализация <see cref="ILogger"/>, отправляющая записи лога на удалённый сервер логирования 
    /// через HTTP.
    /// </summary>
    /// <param name="httpClient"></param>
    /// <param name="fallback"></param>
    public class HttpLogger(HttpClient httpClient, ILogger fallback) : ILogger
    {
        private sealed record LogRequest(string Message, LogLevel Level);

        /// <summary>
        /// Отправляет сообщение на сервис логирования.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="level">Уровень важности сообщения.</param>
        public void Log(string message, LogLevel level)
        {
            try
            {
                using HttpResponseMessage response = httpClient
                    .PostAsJsonAsync("api/logs", new LogRequest(message, level)).GetAwaiter().GetResult();
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                fallback.Log($"[сервис логирования недоступен] {message}", level);
            }
        }
    }
}