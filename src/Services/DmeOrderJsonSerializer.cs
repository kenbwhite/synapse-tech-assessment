using Synapse.SignalBoosterExample.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Synapse.SignalBoosterExample.Services
{
    public class DmeOrderJsonSerializer : IDmeOrderSerializer
    {
        private readonly JsonSerializerOptions _options;

        public DmeOrderJsonSerializer()
        {
            _options = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                WriteIndented = true
            };
        }

        public string Serialize(DmeOrder order)
        {
            return JsonSerializer.Serialize(order, _options);
        }
    }
}