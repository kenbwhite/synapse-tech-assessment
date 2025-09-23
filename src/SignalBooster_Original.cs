
using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Text.Json.Serialization;
using Synapse.SignalBoosterExample.Models;
using Microsoft.Extensions.Configuration;

namespace Synapse.SignalBoosterExample
{
    /// <summary>
    /// Handles quantum flux state propagation from physician records.
    /// </summary>
    class Program
    {
        static int Main(string[] args)
        {
            // Load configuration from appsettings.json using Microsoft.Extensions.Configuration
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var appSettings = new Models.AppSettings();
            config.Bind(appSettings);

            var logFile = appSettings.Logging.FilePath ?? "signalbooster.log";
            var dataDir = appSettings.Data.Directory ?? "data";
            var filePattern = appSettings.Data.FilePattern ?? "physician_note*.txt";
            var apiUrl = appSettings.Api.Endpoint ?? "https://alert-api.com/DrExtract";

            var logger = new SimpleFileLogger("SignalBooster", logFile);
            if (!Directory.Exists(dataDir))
            {
                logger.Log(Microsoft.Extensions.Logging.LogLevel.Error, new Microsoft.Extensions.Logging.EventId(1, "DirMissing"), $"Data directory '{dataDir}' not found. Exiting.", null, (s, e) => s);
                return 1;
            }

            var noteFiles = Directory.GetFiles(dataDir, filePattern);
            if (noteFiles.Length == 0)
            {
                logger.Log(Microsoft.Extensions.Logging.LogLevel.Error, new Microsoft.Extensions.Logging.EventId(2, "NoNotes"), $"No {filePattern} files found in '{dataDir}'. Exiting.", null, (s, e) => s);
                return 1;
            }

            foreach (var noteFile in noteFiles)
            {
                var fileNoteReader = new Services.FileNoteReader(noteFile);
                string noteText = fileNoteReader.ReadNote();
                logger.Log(Microsoft.Extensions.Logging.LogLevel.Information, new Microsoft.Extensions.Logging.EventId(3, "Processing"), $"Processing note file: {noteFile}", null, (s, e) => s);

                var extractor = new Services.DmeOrderExtractor();
                var extractedOrder = extractor.Extract(noteText);

                var jsonPayload = JsonSerializer.Serialize(extractedOrder, new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, WriteIndented = true });

                using (var httpClient = new HttpClient())
                {
                    var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                    var response = httpClient.PostAsync(apiUrl, httpContent).GetAwaiter().GetResult();
                }
            }

            return 0;
        }
    }
}
