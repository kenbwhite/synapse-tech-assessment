using System;

namespace Synapse.SignalBoosterExample.Models
{
    public class DmeOrder
    {
        public string device { get; set; } = string.Empty;
        public string? mask_type { get; set; }
        public string[]? add_ons { get; set; }
        public string? qualifier { get; set; }
        public string ordering_provider { get; set; } = string.Empty;
        public string? liters { get; set; }
        public string? usage { get; set; }
    }
}
