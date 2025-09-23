using Synapse.SignalBoosterExample.Models;
using System;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;

namespace Synapse.SignalBoosterExample.Services
{

    public class DmeOrderExtractor : IDmeOrderExtractor
    {
        private readonly ILogger _logger;

        public DmeOrderExtractor(ILogger? logger = null)
        {
            if (logger is not null)
                _logger = logger;
            else
                _logger = new Synapse.SignalBoosterExample.SimpleFileLogger("DmeOrderExtractor", "DmeOrderExtractor.log");
        }

        public DmeOrder Extract(string noteText)
        {
            var order = new DmeOrder();
            try
            {
                _logger.LogInformation("Starting DME order extraction.");
                if (string.IsNullOrWhiteSpace(noteText))
                {
                    _logger.LogWarning("Note text is null or whitespace. Returning empty order.");
                    return order;
                }

                // Device type
                if (noteText.Contains("CPAP", StringComparison.OrdinalIgnoreCase))
                {
                    order.DeviceType = "CPAP";
                    _logger.LogInformation("DeviceType detected: CPAP");
                }
                else if (noteText.Contains("oxygen", StringComparison.OrdinalIgnoreCase))
                {
                    order.DeviceType = "Oxygen Tank";
                    _logger.LogInformation("DeviceType detected: Oxygen Tank");
                }

                // Mask
                if (noteText.Contains("full face mask", StringComparison.OrdinalIgnoreCase))
                {
                    order.Mask = "Full Face Mask";
                    _logger.LogInformation("Mask detected: Full Face Mask");
                }
                else if (noteText.Contains("nasal mask", StringComparison.OrdinalIgnoreCase))
                {
                    order.Mask = "Nasal Mask";
                    _logger.LogInformation("Mask detected: Nasal Mask");
                }

                // Add-ons (can be extended to multiple add-ons)
                var addOns = new System.Collections.Generic.List<string>();
                if (noteText.Contains("heated humidifier", StringComparison.OrdinalIgnoreCase))
                {
                    addOns.Add("Heated Humidifier");
                    _logger.LogInformation("AddOn detected: Heated Humidifier");
                }
                // Add more add-on extraction logic here as needed
                order.AddOns = addOns.Count > 0 ? addOns.ToArray() : null;

                // Liters and Usage (for Oxygen Tank)
                if (order.DeviceType == "Oxygen Tank")
                {
                    // Example: "2 liters per minute" or "Usage: nocturnal"
                    var litersMatch = Regex.Match(noteText, @"(\d+\s*liters?)", RegexOptions.IgnoreCase);
                    if (litersMatch.Success)
                    {
                        order.Liters = litersMatch.Groups[1].Value.Trim();
                        _logger.LogInformation($"Liters detected: {order.Liters}");
                    }

                    var usageMatch = Regex.Match(noteText, @"Usage:\s*([^\.]+)", RegexOptions.IgnoreCase);
                    if (usageMatch.Success)
                    {
                        order.Usage = usageMatch.Groups[1].Value.Trim();
                        _logger.LogInformation($"Usage detected: {order.Usage}");
                    }
                }

                // Qualifier
                var qualifierMatch = Regex.Match(noteText, @"Qualifier:\s*([^\.]+)", RegexOptions.IgnoreCase);
                if (qualifierMatch.Success)
                {
                    order.Qualifier = qualifierMatch.Groups[1].Value.Trim();
                    _logger.LogInformation($"Qualifier detected: {order.Qualifier}");
                }

                // Provider (capture up to next period or end of string)
                var providerMatch = Regex.Match(noteText, @"Provider:\s*([^\.]+\.[^\.]*)", RegexOptions.IgnoreCase);
                if (providerMatch.Success)
                {
                    order.Provider = providerMatch.Groups[1].Value.Trim();
                    _logger.LogInformation($"Provider detected: {order.Provider}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during DME order extraction.");
            }
            return order;
        }
    }
}