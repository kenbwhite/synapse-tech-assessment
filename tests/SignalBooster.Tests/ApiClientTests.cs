using Microsoft.VisualStudio.TestTools.UnitTesting;
using Synapse.SignalBoosterExample.Services;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Shouldly;

namespace SignalBooster.Tests
{
    public class FakeHttpMessageHandler : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }
        public string? LastContent { get; private set; }
        public HttpStatusCode ResponseCode { get; set; } = HttpStatusCode.OK;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            LastContent = request.Content?.ReadAsStringAsync().Result;
            return Task.FromResult(new HttpResponseMessage(ResponseCode));
        }
    }

    [TestClass]
    public class ApiClientTests
    {
        [TestMethod]
        public async Task PostOrderAsync_SendsCorrectRequest()
        {
            var handler = new FakeHttpMessageHandler();
            var httpClient = new HttpClient(handler);
            var apiClient = new ApiClient(httpClient);
            var apiUrl = "https://example.com/api";
            var jsonPayload = "{\"foo\":\"bar\"}";

            await apiClient.PostOrderAsync(apiUrl, jsonPayload);

            handler.LastRequest.ShouldNotBeNull();
            handler.LastRequest!.RequestUri!.ToString().ShouldBe(apiUrl);
            handler.LastRequest.Method.ShouldBe(HttpMethod.Post);
            handler.LastContent.ShouldBe(jsonPayload);
            handler.LastRequest.Content!.Headers.ContentType!.MediaType.ShouldBe("application/json");
        }

        [TestMethod]
        public async Task PostOrderAsync_ThrowsOnNonSuccess()
        {
            var handler = new FakeHttpMessageHandler { ResponseCode = HttpStatusCode.BadRequest };
            var httpClient = new HttpClient(handler);
            var apiClient = new ApiClient(httpClient);
            var apiUrl = "https://example.com/api";
            var jsonPayload = "{}";

            await Should.ThrowAsync<HttpRequestException>(async () =>
                await apiClient.PostOrderAsync(apiUrl, jsonPayload));
        }
    }
}
