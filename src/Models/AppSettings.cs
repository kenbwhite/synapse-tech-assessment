using System;

namespace Synapse.SignalBoosterExample.Models
{
    public class AppSettings
    {
        public LoggingSettings Logging { get; set; } = new LoggingSettings();
        public DataSettings Data { get; set; } = new DataSettings();
        public ApiSettings Api { get; set; } = new ApiSettings();
    }

    public class LoggingSettings
    {
        public string? FilePath { get; set; }
    }

    public class DataSettings
    {
        public string? Directory { get; set; }
        public string? FilePattern { get; set; }
    }

    public class ApiSettings
    {
        public string? Endpoint { get; set; }
    }
}
