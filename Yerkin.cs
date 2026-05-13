using System;

namespace LoggerAdapterExample
{
    interface ILogger
    {
        void LogInfo(string message);
        void LogWarning(string message);
        void LogError(string message);
    }

    class OldLogger : ILogger
    {
        public void LogInfo(string message)
        {
            Console.WriteLine("[OLD INFO] " + message);
        }

        public void LogWarning(string message)
        {
            Console.WriteLine("[OLD WARNING] " + message);
        }

        public void LogError(string message)
        {
            Console.WriteLine("[OLD ERROR] " + message);
        }
    }

    class NewCloudLogger
    {
        public void SendLog(string level, string message)
        {
            Console.WriteLine("[CLOUD " + level + "] " + message);
        }
    }

    class LoggerAdapter : ILogger
    {
        private NewCloudLogger newLogger;

        public LoggerAdapter(NewCloudLogger logger)
        {
            newLogger = logger;
        }

        public void LogInfo(string message)
        {
            newLogger.SendLog("INFO", message);
        }

        public void LogWarning(string message)
        {
            newLogger.SendLog("WARNING", message);
        }

        public void LogError(string message)
        {
            newLogger.SendLog("ERROR", message);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string loggerType = "new";

            ILogger logger;

            if (loggerType == "old")
            {
                logger = new OldLogger();
            }
            else
            {
                logger = new LoggerAdapter(new NewCloudLogger());
            }

            logger.LogInfo("Приложение запущено");
            logger.LogWarning("Предупреждение");
            logger.LogError("Ошибка");

            Console.ReadLine();
        }
    }
}
