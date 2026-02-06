namespace log4net
{
    public interface ILog
    {
        void Info(object message, string result);
        void Info(string message);
        void Error(string message);
        void Error(string message, System.Exception ex);
        void Error(object message);
    }

    internal sealed class ConsoleLog : ILog
    {
        private readonly string _name;
        public ConsoleLog(string name) => _name = name;

        public void Info(object message) => Write("INFO", message?.ToString());
        public void Info(string message) => Write("INFO", message);
        public void Error(string message) => Write("ERROR", message);
        public void Error(object message) => Write("ERROR", message?.ToString());
        public void Error(string message, System.Exception ex) => Write("ERROR", message + " | " + ex);

        private void Write(string level, string? message)
        {
            var ts = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            System.Console.WriteLine($"[{ts}] {level} {_name} - {message}");
        }

        public void Info(object message, string result)
        {
            throw new NotImplementedException();
        }
    }

    public static class LogManager
    {
        public static ILog GetLogger(System.Type type) => new ConsoleLog(type.FullName ?? type.Name);
        public static ILog GetLogger(string name) => new ConsoleLog(name);
    }
}
