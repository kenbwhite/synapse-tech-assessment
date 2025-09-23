using Synapse.SignalBoosterExample.Models;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace Synapse.SignalBoosterExample.Services
{


    public class DmeOrderJsonSerializer : IDmeOrderSerializer
    {
        private readonly JsonSerializerOptions _options;
        private readonly ILogger _logger;

        public DmeOrderJsonSerializer(ILogger? logger = null)
        {
            _options = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                WriteIndented = true
            };
            if (logger is not null)
                _logger = logger;
            else
                _logger = new Synapse.SignalBoosterExample.SimpleFileLogger("DmeOrderJsonSerializer", "DmeOrderJsonSerializer.log");
        }

        public string Serialize(DmeOrder order)
        {
            try
            {
                _logger.LogInformation("Serializing DmeOrder to JSON.");
                var json = JsonSerializer.Serialize(order, _options);
                _logger.LogDebug($"Serialized JSON: {json}");
                return json;
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error serializing DmeOrder to JSON.");
                throw;
            }
        }
    }
}