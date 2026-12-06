using TODO.Interfaces;
using TODO.Logging;
using TODO.Services;
using TODO.UI;

namespace TODO
{
    internal class Program
    {
        static void Main()
        {
            string logPath = Path.Combine(AppContext.BaseDirectory, "Logs", "program.log");
            FileLogger fileLogger = new(logPath);

            using HttpClient logHttpClient = new()
            {
                BaseAddress = new Uri("http://localhost:5150/"),
                Timeout = TimeSpan.FromSeconds(2)
            };
            HttpLogger logger = new(logHttpClient, fileLogger);

            using HttpClient tasksHttpClient = new()
            {
                BaseAddress = new Uri("http://localhost:5160/"),
                Timeout = TimeSpan.FromSeconds(5)
            };
            TaskServiceClient client = new(tasksHttpClient);

            logger.Log("Начало работы программы", LogLevel.Information);

            try
            {
                App app = new(client);

                app.Run();
            }
            finally
            {
                logger.Log("Завершение работы программы", LogLevel.Information);
            }
        }
    }
}