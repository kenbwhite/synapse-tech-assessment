using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Synapse.SignalBoosterExample.Services
{
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient(HttpClient? httpClient = null)
        {
            _httpClient = httpClient ?? new HttpClient();
        }

        public async Task PostOrderAsync(string apiUrl, string jsonPayload)
        {
            var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(apiUrl, httpContent);
            response.EnsureSuccessStatusCode();
        }
    }
}