using System;

using System.Text.Json.Serialization;

namespace Synapse.SignalBoosterExample.Models
{
    public class DmeOrder
    {
        [JsonPropertyName("deviceType")]
        public string? DeviceType { get; set; }

        [JsonPropertyName("mask")]
        public string? Mask { get; set; }


    [JsonPropertyName("addOns")]
    public string[]? AddOns { get; set; }
    [JsonPropertyName("liters")]
    public string? Liters { get; set; }

    [JsonPropertyName("usage")]
    public string? Usage { get; set; }

        [JsonPropertyName("qualifier")]
        public string? Qualifier { get; set; }

        [JsonPropertyName("provider")]
        public string? Provider { get; set; }
    }
}
