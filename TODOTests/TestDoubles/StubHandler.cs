namespace TODOTests.TestDoubles
{
    /// <summary>
    /// Запрос, который получил подставной обработчик.
    /// </summary>
    public record RecordedRequest(HttpMethod Method, Uri? Uri, string? Body);

    /// <summary>
    /// Подставной HTTP-обработчик: запоминает запросы и возвращает заданный ответ,
    /// поэтому тесты не требуют запущенных сервисов.
    /// </summary>
    public class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<RecordedRequest> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
                                                                     CancellationToken cancellationToken)
        {
            string? body = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);

            Requests.Add(new RecordedRequest(request.Method, request.RequestUri, body));

            return respond(request);
        }
    }
}
