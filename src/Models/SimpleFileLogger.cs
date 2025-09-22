using Microsoft.Extensions.Logging;
using System;
using System.IO;

namespace Synapse.SignalBoosterExample
{
    public class SimpleFileLogger : ILogger
    {
        private readonly string _filePath;
        private readonly string _categoryName;
        private static readonly object _lock = new object();

        public SimpleFileLogger(string categoryName, string filePath)
        {
            _categoryName = categoryName;
            _filePath = filePath;
        }

        public IDisposable BeginScope<TState>(TState state) => null!;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel)) return;
            var message = $"{DateTime.Now:u} [{logLevel}] {_categoryName}: {formatter(state, exception)}";
            lock (_lock)
            {
                File.AppendAllText(_filePath, message + Environment.NewLine);
            }
        }
    }

    public class SimpleFileLoggerProvider : ILoggerProvider
    {
        private readonly string _filePath;
        public SimpleFileLoggerProvider(string filePath) => _filePath = filePath;
        public ILogger CreateLogger(string categoryName) => new SimpleFileLogger(categoryName, _filePath);
        public void Dispose() { }
    }
}
