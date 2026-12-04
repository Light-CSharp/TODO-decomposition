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
            FileLogger logger = new(logPath);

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