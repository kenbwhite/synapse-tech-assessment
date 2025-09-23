using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Synapse.SignalBoosterExample.Models;

namespace Synapse.SignalBoosterExample.Services
{
    public class OrderProcessingService : IOrderProcessingService
    {
        private readonly INoteReader _noteReader;
        private readonly IDmeOrderExtractor _extractor;
        private readonly IDmeOrderSerializer _serializer;
        private readonly IApiClient _apiClient;
        private readonly ILogger<OrderProcessingService> _logger;

        public OrderProcessingService(
            INoteReader noteReader,
            IDmeOrderExtractor extractor,
            IDmeOrderSerializer serializer,
            IApiClient apiClient,
            ILogger<OrderProcessingService> logger)
        {
            _noteReader = noteReader;
            _extractor = extractor;
            _serializer = serializer;
            _apiClient = apiClient;
            _logger = logger;
        }

        public async Task ProcessOrderAsync(string noteFilePath, string apiUrl)
        {
            try
            {
                _logger.LogInformation($"Processing file: {noteFilePath}");
                var noteReader = new FileNoteReader(noteFilePath);
                var note = noteReader.ReadNote();
                var order = _extractor.Extract(note);
                var json = _serializer.Serialize(order);
                _logger.LogInformation($"Extracted order: {json}");
                await _apiClient.PostOrderAsync(apiUrl, json);
                _logger.LogInformation($"Order posted successfully for file: {noteFilePath}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to process file: {noteFilePath}");
            }
        }
    }
}
