using System;
using System.IO;

namespace EnterpriseWPFApp.Shared.Logging
{
    public class Logger : ILogger
    {
        private readonly string _logDirectory;

        public Logger(string? logDirectory = null)
        {
            _logDirectory = logDirectory ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "EnterpriseWPFApp", "Logs");

            if (!Directory.Exists(_logDirectory))
                Directory.CreateDirectory(_logDirectory);
        }

        public void LogInfo(string message) => WriteLog("INFO", message);
        public void LogWarning(string message) => WriteLog("WARNING", message);
        public void LogError(string message, Exception? ex = null) =>
            WriteLog("ERROR", $"{message} {ex?.ToString()}");
        public void LogDebug(string message) => WriteLog("DEBUG", message);

        private void WriteLog(string level, string message)
        {
            try
            {
                var logFilePath = Path.Combine(_logDirectory, $"Log_{DateTime.Now:yyyy-MM-dd}.txt");
                var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}{Environment.NewLine}";
                File.AppendAllText(logFilePath, logEntry);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logging error: {ex.Message}");
            }
        }
    }
}