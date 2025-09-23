using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Shouldly;
using Synapse.SignalBoosterExample.Models;
using Synapse.SignalBoosterExample.Services;

namespace SignalBooster.Tests
{
    [TestClass]
    public class OrderProcessingServiceTests
    {
        [TestMethod]
        public async Task ProcessOrderAsync_SuccessfulFlow_LogsAndPostsOrder()
        {
            // Arrange
            var note = "Sample physician note";
            var extractedOrder = new DmeOrder { DeviceType = "CPAP" };
            var json = "{\"Device\":\"CPAP\"}";
            var apiUrl = "https://alert-api.com/DrExtract";
            var noteFilePath = "test_note.txt";

            var extractorMock = new Mock<IDmeOrderExtractor>();
            extractorMock.Setup(x => x.Extract(note)).Returns(extractedOrder);

            var serializerMock = new Mock<IDmeOrderSerializer>();
            serializerMock.Setup(x => x.Serialize(extractedOrder)).Returns(json);

            var apiClientMock = new Mock<IApiClient>();
            apiClientMock.Setup(x => x.PostOrderAsync(apiUrl, json)).Returns(Task.CompletedTask);

            var loggerMock = new Mock<ILogger<OrderProcessingService>>();

            // Use a stub note reader (since OrderProcessingService creates FileNoteReader directly)
            // We'll use a temp file for this test
            System.IO.File.WriteAllText(noteFilePath, note);

            var service = new OrderProcessingService(
                default!, // not used
                extractorMock.Object,
                serializerMock.Object,
                apiClientMock.Object,
                loggerMock.Object
            );

            // Act
            await service.ProcessOrderAsync(noteFilePath, apiUrl);

            // Assert
            extractorMock.Verify(x => x.Extract(note), Times.Once);
            serializerMock.Verify(x => x.Serialize(extractedOrder), Times.Once);
            apiClientMock.Verify(x => x.PostOrderAsync(apiUrl, json), Times.Once);
            loggerMock.Invocations.Count.ShouldBeGreaterThan(0);

            // Cleanup
            System.IO.File.Delete(noteFilePath);
        }

        [TestMethod]
        public async Task ProcessOrderAsync_FileNotFound_LogsError()
        {
            // Arrange
            var noteFilePath = "nonexistent.txt";
            var apiUrl = "https://alert-api.com/DrExtract";

            var extractorMock = new Mock<IDmeOrderExtractor>();
            var serializerMock = new Mock<IDmeOrderSerializer>();
            var apiClientMock = new Mock<IApiClient>();
            var loggerMock = new Mock<ILogger<OrderProcessingService>>();

            var service = new OrderProcessingService(
                default!,
                extractorMock.Object,
                serializerMock.Object,
                apiClientMock.Object,
                loggerMock.Object
            );

            // Act
            await service.ProcessOrderAsync(noteFilePath, apiUrl);

            // Assert
            loggerMock.Invocations.Count.ShouldBeGreaterThan(0);
        }
    }
}
