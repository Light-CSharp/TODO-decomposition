using System.Net;
using System.Text;
using TODO.Domain;
using TODO.Services;
using TODOTests.TestDoubles;

namespace TODOTests.Services
{
    public class TaskServiceClientTests
    {
        private const string TaskJson =
            """{"id":"11111111-1111-1111-1111-111111111111","title":"A","description":null,"priority":3,"status":1}""";

        private static TaskServiceClient CreateClient(StubHandler handler)
            => new(new HttpClient(handler) { BaseAddress = new Uri("http://localhost/") });

        private static HttpResponseMessage Json(string json, HttpStatusCode status = HttpStatusCode.OK)
            => new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

        [Fact]
        public void GetAll_ReturnsTasksFromService()
        {
            StubHandler handler = new(_ => Json($"[{TaskJson}]"));
            TaskServiceClient client = CreateClient(handler);

            var task = Assert.Single(client.GetAll());

            Assert.Equal(Guid.Parse("11111111-1111-1111-1111-111111111111"), task.Id);
            Assert.Equal("A", task.Title);
            Assert.Null(task.Description);
            Assert.Equal(Priority.High, task.Priority);
            Assert.Equal(Status.Created, task.Status);
        }

        [Fact]
        public void Get_WithoutParameters_UsesPlainUrl()
        {
            StubHandler handler = new(_ => Json("[]"));

            CreateClient(handler).Get();

            Assert.Equal("/api/tasks", handler.Requests[0].Uri!.PathAndQuery);
        }

        [Fact]
        public void Get_WithFilterAndSort_BuildsQuery()
        {
            StubHandler handler = new(_ => Json("[]"));

            CreateClient(handler).Get(Priority.High, Status.Completed, SortField.Title, SortDirection.Descending);

            Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
            Assert.Equal("/api/tasks?priority=3&status=3&sortBy=1&direction=2",
                         handler.Requests[0].Uri!.PathAndQuery);
        }

        [Fact]
        public void Add_SendsTaskAndReturnsCreatedTask()
        {
            StubHandler handler = new(_ => Json(TaskJson, HttpStatusCode.Created));

            var created = CreateClient(handler).Add("Test", "desc", Priority.Low, Status.InProgress);

            RecordedRequest request = Assert.Single(handler.Requests);
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("/api/tasks", request.Uri!.PathAndQuery);
            Assert.Contains("\"title\":\"Test\"", request.Body);
            Assert.Contains("\"priority\":1", request.Body);
            Assert.Contains("\"status\":2", request.Body);
            Assert.Equal("A", created.Title);
        }

        [Fact]
        public void Change_SendsPutWithTaskId()
        {
            Guid id = Guid.NewGuid();
            StubHandler handler = new(_ => Json(TaskJson));

            CreateClient(handler).Change(id, "New");

            RecordedRequest request = Assert.Single(handler.Requests);
            Assert.Equal(HttpMethod.Put, request.Method);
            Assert.Equal($"/api/tasks/{id}", request.Uri!.PathAndQuery);
            Assert.Contains("\"title\":\"New\"", request.Body);
        }

        [Fact]
        public void Remove_Success_SendsDelete()
        {
            Guid id = Guid.NewGuid();
            StubHandler handler = new(_ => new HttpResponseMessage(HttpStatusCode.NoContent));

            CreateClient(handler).Remove(id);

            RecordedRequest request = Assert.Single(handler.Requests);
            Assert.Equal(HttpMethod.Delete, request.Method);
            Assert.Equal($"/api/tasks/{id}", request.Uri!.PathAndQuery);
        }

        [Fact]
        public void Remove_NotFound_ThrowsServiceException()
        {
            StubHandler handler = new(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
            TaskServiceClient client = CreateClient(handler);

            var exception = Assert.Throws<TaskServiceException>(() => client.Remove(Guid.NewGuid()));

            Assert.Contains("не найдена", exception.Message);
        }

        [Fact]
        public void GetAll_ServerError_ThrowsServiceExceptionWithCode()
        {
            StubHandler handler = new(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
            TaskServiceClient client = CreateClient(handler);

            var exception = Assert.Throws<TaskServiceException>(() => client.GetAll());

            Assert.Contains("500", exception.Message);
        }

        [Fact]
        public void GetAll_ServiceUnavailable_ThrowsServiceException()
        {
            StubHandler handler = new(_ => throw new HttpRequestException());
            TaskServiceClient client = CreateClient(handler);

            var exception = Assert.Throws<TaskServiceException>(() => client.GetAll());

            Assert.Contains("недоступен", exception.Message);
            Assert.IsType<HttpRequestException>(exception.InnerException);
        }

        [Fact]
        public void GetAll_InvalidJson_ThrowsServiceException()
        {
            StubHandler handler = new(_ => Json("это не JSON"));
            TaskServiceClient client = CreateClient(handler);

            Assert.Throws<TaskServiceException>(() => client.GetAll());
        }
    }
}
