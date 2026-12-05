using TODO.TasksService.Domain;
using TODO.TasksService.Interfaces;
using TODO.TasksService.Logging;
using TODO.TasksService.Repositories;
using TODO.TasksService.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<IRepository<UserTask>, UserTaskRepository>();
builder.Services.AddSingleton<ILogger>(_ =>
{
    string logPath = Path.Combine(AppContext.BaseDirectory, "Logs", "tasks-service.log");
    FileLogger fileLogger = new(logPath);

    HttpClient httpClient = new()
    {
        BaseAddress = new Uri(builder.Configuration["LoggingService:BaseAddress"] ?? "http://localhost:5150/"),
        Timeout = TimeSpan.FromSeconds(2)
    };

    return new HttpLogger(httpClient, fileLogger);
});
builder.Services.AddSingleton<UserTaskManager>();

WebApplication app = builder.Build();
app.UseAuthorization();
app.MapControllers();

app.Run();