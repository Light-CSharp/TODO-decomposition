using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TODO.Domain;
using TODO.Dtos;

namespace TODO.Services
{
    /// <summary>
    /// Описывает возможные направления сортировки.
    /// </summary>
    public enum SortDirection : byte
    {
        Ascending = 1,
        Descending = 2,
    }

    /// <summary>
    /// Описывает поля, по которым сервис умеет сортировать задачи.
    /// </summary>
    public enum SortField : byte
    {
        Title = 1,
        Priority = 2,
        Status = 3
    }

    /// <summary>
    /// Клиент сервиса задач. Отправляет HTTP-запросы и возвращает готовые данные.
    /// </summary>
    /// <param name="httpClient">HTTP-клиент с адресом сервиса задач.</param>
    public class TaskServiceClient(HttpClient httpClient)
    {
        private const string TasksUrl = "api/tasks";

        /// <summary>
        /// Возвращает список задач, при необходимости отфильтрованный и отсортированный сервисом.
        /// </summary>
        public IReadOnlyList<TaskDto> Get(Priority? priority = null, Status? status = null,
                                          SortField? sortBy = null, SortDirection direction = SortDirection.Ascending)
        {
            List<string> query = [];

            if (priority is not null)
            {
                query.Add($"priority={(int)priority}");
            }

            if (status is not null)
            {
                query.Add($"status={(int)status}");
            }

            if (sortBy is not null)
            {
                query.Add($"sortBy={(int)sortBy}");
                query.Add($"direction={(int)direction}");
            }

            string url = query.Count == 0 ? TasksUrl : $"{TasksUrl}?{string.Join('&', query)}";

            using HttpResponseMessage response = Send(() => httpClient.GetAsync(url));
            return Read<List<TaskDto>>(response) ?? [];
        }

        /// <summary>
        /// Возвращает все задачи.
        /// </summary>
        public IReadOnlyList<TaskDto> GetAll() => Get();

        /// <summary>
        /// Добавляет задачу и возвращает созданную сервисом задачу.
        /// </summary>
        public TaskDto Add(string title, string? description = null,
                           Priority priority = Priority.Normal, Status status = Status.Created)
        {
            TaskRequest request = new(title, description, priority, status);

            using HttpResponseMessage response = Send(() => httpClient.PostAsJsonAsync(TasksUrl, request));
            return ReadTask(response);
        }

        /// <summary>
        /// Изменяет задачу и возвращает обновлённую задачу.
        /// </summary>
        public TaskDto Change(Guid id, string title, string? description = null,
                              Priority priority = Priority.Normal, Status status = Status.Created)
        {
            TaskRequest request = new(title, description, priority, status);

            using HttpResponseMessage response = Send(() => httpClient.PutAsJsonAsync($"{TasksUrl}/{id}", request));
            return ReadTask(response);
        }

        /// <summary>
        /// Удаляет задачу.
        /// </summary>
        public void Remove(Guid id)
        {
            using HttpResponseMessage response = Send(() => httpClient.DeleteAsync($"{TasksUrl}/{id}"));
            EnsureSuccess(response);
        }

        private static HttpResponseMessage Send(Func<Task<HttpResponseMessage>> request)
        {
            try
            {
                return request().GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new TaskServiceException("Сервис задач недоступен. Проверьте, что он запущен, и повторите попытку.", ex);
            }
        }

        private static void EnsureSuccess(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            string message = response.StatusCode == HttpStatusCode.NotFound 
                ? "Задача не найдена. Возможно, она уже удалена." 
                : $"Сервис задач вернул ошибку: {(int)response.StatusCode}.";

            throw new TaskServiceException(message);
        }

        private static T? Read<T>(HttpResponseMessage response)
        {
            EnsureSuccess(response);

            try
            {
                return response.Content.ReadFromJsonAsync<T>().GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                throw new TaskServiceException("Не удалось прочитать ответ сервиса задач.", ex);
            }
        }

        private static TaskDto ReadTask(HttpResponseMessage response)
            => Read<TaskDto>(response) ?? throw new TaskServiceException("Сервис задач вернул пустой ответ.");
    }
}