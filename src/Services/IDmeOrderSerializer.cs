using Synapse.SignalBoosterExample.Models;

namespace Synapse.SignalBoosterExample.Services
{
    public interface IDmeOrderSerializer
    {
        string Serialize(DmeOrder order);
    }
}