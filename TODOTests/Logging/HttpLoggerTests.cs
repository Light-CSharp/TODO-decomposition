using System.Net;
using TODO.Interfaces;
using TODO.Logging;
using TODOTests.TestDoubles;

namespace TODOTests.Logging
{
    public class HttpLoggerTests
    {
        private static HttpClient CreateHttpClient(StubHandler handler)
            => new(handler) { BaseAddress = new Uri("http://localhost/") };

        [Fact]
        public void Log_Success_SendsRequestAndDoesNotUseFallback()
        {
            StubHandler handler = new(_ => new HttpResponseMessage(HttpStatusCode.NoContent));
            RecordingLogger fallback = new();
            HttpLogger logger = new(CreateHttpClient(handler), fallback);

            logger.Log("сообщение", LogLevel.Warning);

            RecordedRequest request = Assert.Single(handler.Requests);
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("/api/logs", request.Uri!.PathAndQuery);
            Assert.Contains("\"level\":2", request.Body);
            Assert.Empty(fallback.Entries);
        }

        [Fact]
        public void Log_ServiceUnavailable_UsesFallback()
        {
            StubHandler handler = new(_ => throw new HttpRequestException());
            RecordingLogger fallback = new();
            HttpLogger logger = new(CreateHttpClient(handler), fallback);

            logger.Log("сообщение", LogLevel.Information);

            var entry = Assert.Single(fallback.Entries);
            Assert.Contains("сервис логирования недоступен", entry.Message);
            Assert.Contains("сообщение", entry.Message);
            Assert.Equal(LogLevel.Information, entry.Level);
        }

        [Fact]
        public void Log_ServerError_UsesFallback()
        {
            StubHandler handler = new(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
            RecordingLogger fallback = new();
            HttpLogger logger = new(CreateHttpClient(handler), fallback);

            logger.Log("сообщение", LogLevel.Error);

            Assert.Single(fallback.Entries);
        }
    }
}
