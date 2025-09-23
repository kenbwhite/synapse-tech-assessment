using Synapse.SignalBoosterExample.Models;

namespace Synapse.SignalBoosterExample.Services
{
    public interface IDmeOrderExtractor
    {
        DmeOrder Extract(string noteText);
    }
}