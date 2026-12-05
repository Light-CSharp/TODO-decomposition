using TODO.Interfaces;
using TODO.Logging;
using TODO.Repositories;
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

            using HttpClient httpClient = new()
            {
                BaseAddress = new Uri("http://localhost:5150/"),
                Timeout = TimeSpan.FromSeconds(2)
            };
            HttpLogger logger = new(httpClient, fileLogger);

            logger.Log("Начало работы программы", LogLevel.Information);

            try
            {
                UserTaskManager manager = new(new UserTaskRepository(), logger);
                App app = new(manager);

                app.Run();
            }
            finally
            {
                logger.Log("Завершение работы программы", LogLevel.Information);
            }
        }
    }
}