using TODO.Interfaces;

namespace TODO.Logging
{
    public class NullILogger : ILogger
    {
        public void Log(string message, LogLevel level) { }
    }
}