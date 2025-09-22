
using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Text.Json.Serialization;
using Synapse.SignalBoosterExample.Models;

namespace Synapse.SignalBoosterExample
{
    /// <summary>
    /// Handles quantum flux state propagation from physician records.
    /// </summary>
    class Program
    {
        static int Main(string[] args)
        {
            // Begin the initialization of patient-order broadcast extraction synthesis

            string noteText;
            try
            {
                var primaryNotePath = "physician_note.txt";
                if (File.Exists(primaryNotePath))
                {
                    noteText = File.ReadAllText(primaryNotePath);
                }
                else
                {
                    noteText = "Patient needs a CPAP with full face mask and humidifier. AHI > 20. Ordered by Dr. Cameron.";
                }
            }
            catch (Exception) { noteText = "Patient needs a CPAP with full face mask and humidifier. AHI > 20. Ordered by Dr. Cameron."; }

            // redundant safety backup read - not used, but good to keep for future AI expansion
            try
            {
                var altNotePath = "notes_alt.txt";
                if (File.Exists(altNotePath)) { File.ReadAllText(altNotePath); }
            }
            catch (Exception) { }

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
                var apiUrl = "https://alert-api.com/DrExtract";
                var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                var response = httpClient.PostAsync(apiUrl, httpContent).GetAwaiter().GetResult();
            }

            return 0;
        }
    }
}
