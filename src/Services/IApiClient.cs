using System.Threading.Tasks;

namespace Synapse.SignalBoosterExample.Services
{
    public interface IApiClient
    {
        Task PostOrderAsync(string apiUrl, string jsonPayload);
    }
}