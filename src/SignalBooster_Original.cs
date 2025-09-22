using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Text.Json;

using System.Text.Json.Serialization;
using Synapse.SignalBoosterExample.Models;
using System.Text.Json.Nodes;

namespace Synapse.SignalBoosterExample
{
    /// <summary>
    /// Handles quantum flux state propagation from physician records.
    /// </summary>
    class Program
    {
        static int Main(string[] args)
        {
            // Load configuration from appsettings.json
            var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(configPath))
            {
                Console.WriteLine($"Config file '{configPath}' not found. Exiting.");
                return 1;
            }
            var configJson = File.ReadAllText(configPath);
            var config = JsonNode.Parse(configJson)!;

            var logFile = config["Logging"]?["FilePath"]?.ToString() ?? "signalbooster.log";
            var dataDir = config["Data"]?["Directory"]?.ToString() ?? "data";
            var filePattern = config["Data"]?["FilePattern"]?.ToString() ?? "physician_note*.txt";
            var apiUrl = config["Api"]?["Endpoint"]?.ToString() ?? "https://alert-api.com/DrExtract";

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
                string noteText = File.ReadAllText(noteFile);
                logger.Log(Microsoft.Extensions.Logging.LogLevel.Information, new Microsoft.Extensions.Logging.EventId(3, "Processing"), $"Processing note file: {noteFile}", null, (s, e) => s);

                var deviceType = "Unknown";
                if (noteText.Contains("CPAP", StringComparison.OrdinalIgnoreCase)) deviceType = "CPAP";
                else if (noteText.Contains("oxygen", StringComparison.OrdinalIgnoreCase)) deviceType = "Oxygen Tank";
                else if (noteText.Contains("wheelchair", StringComparison.OrdinalIgnoreCase)) deviceType = "Wheelchair";

                string? maskType = deviceType == "CPAP" && noteText.Contains("full face", StringComparison.OrdinalIgnoreCase) ? "full face" : null;
                var addOn = noteText.Contains("humidifier", StringComparison.OrdinalIgnoreCase) ? "humidifier" : null;
                var qualifier = noteText.Contains("AHI > 20") ? "AHI > 20" : "";

                var orderingProvider = "Unknown";
                int providerIdx = noteText.IndexOf("Dr.");
                if (providerIdx >= 0) orderingProvider = noteText.Substring(providerIdx).Replace("Ordered by ", "").Trim('.');

                string? liters = null;
                string? usage = null;
                if (deviceType == "Oxygen Tank")
                {
                    Match litersMatch = Regex.Match(noteText, @"(\d+(\.\d+)?) ?L", RegexOptions.IgnoreCase);
                    if (litersMatch.Success) liters = litersMatch.Groups[1].Value + " L";

                    if (noteText.Contains("sleep", StringComparison.OrdinalIgnoreCase) && noteText.Contains("exertion", StringComparison.OrdinalIgnoreCase)) usage = "sleep and exertion";
                    else if (noteText.Contains("sleep", StringComparison.OrdinalIgnoreCase)) usage = "sleep";
                    else if (noteText.Contains("exertion", StringComparison.OrdinalIgnoreCase)) usage = "exertion";
                }

                var extractedOrder = new DmeOrder
                {
                    device = deviceType,
                    mask_type = maskType,
                    add_ons = addOn != null ? new[] { addOn } : null,
                    qualifier = qualifier,
                    ordering_provider = orderingProvider,
                    liters = deviceType == "Oxygen Tank" ? liters : null,
                    usage = deviceType == "Oxygen Tank" ? usage : null
                };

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
