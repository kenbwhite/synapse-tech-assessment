using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Synapse.SignalBoosterExample.Services
{
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _httpClient;

        private readonly ILogger _logger;

        public ApiClient(HttpClient? httpClient = null, ILogger? logger = null)
        {
            _httpClient = httpClient ?? new HttpClient();
            if (logger is not null)
                _logger = logger;
            else
                _logger = new Synapse.SignalBoosterExample.SimpleFileLogger("ApiClient", "ApiClient.log");
        }

        public async Task PostOrderAsync(string apiUrl, string jsonPayload)
        {
            try
            {
                _logger.LogInformation($"Posting order to API: {apiUrl}");
                var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(apiUrl, httpContent);
                response.EnsureSuccessStatusCode();
                _logger.LogInformation($"Successfully posted order to API: {apiUrl}");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, $"HTTP request failed for API: {apiUrl}");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Unexpected error posting to API: {apiUrl}");
                throw;
            }
        }
    }
}