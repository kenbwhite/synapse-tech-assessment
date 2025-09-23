using System.Threading.Tasks;

namespace Synapse.SignalBoosterExample.Services
{
    public interface IOrderProcessingService
    {
        Task ProcessOrderAsync(string noteFilePath, string apiUrl);
    }
}
