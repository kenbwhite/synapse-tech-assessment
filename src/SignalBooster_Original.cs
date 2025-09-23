
using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Text.Json.Serialization;
using Synapse.SignalBoosterExample.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Synapse.SignalBoosterExample
{
    /// <summary>
    /// Handles quantum flux state propagation from physician records.
    /// </summary>
    class Program
    {
        static int Main(string[] args)
        {
            // Load configuration from appsettings.json using Microsoft.Extensions.Configuration
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var appSettings = new Models.AppSettings();
            config.Bind(appSettings);

            var logFile = appSettings.Logging.FilePath ?? "signalbooster.log";
            var dataDir = appSettings.Data.Directory ?? "data";
            var filePattern = appSettings.Data.FilePattern ?? "physician_note*.txt";
            var apiUrl = appSettings.Api.Endpoint ?? "https://alert-api.com/DrExtract";

            var loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddProvider(new SimpleFileLoggerProvider(logFile));
            });
            var logger = loggerFactory.CreateLogger("SignalBooster");

            if (!Directory.Exists(dataDir))
            {
                logger.LogError($"Data directory '{dataDir}' not found. Exiting.");
                return 1;
            }


            var serviceCollection = new ServiceCollection();
            serviceCollection.AddSingleton<ILoggerFactory>(loggerFactory);
            serviceCollection.AddSingleton(typeof(ILogger<>), typeof(Logger<>));
            serviceCollection.AddSingleton<Services.IDmeOrderExtractor, Services.DmeOrderExtractor>();
            serviceCollection.AddSingleton<Services.IDmeOrderSerializer, Services.DmeOrderJsonSerializer>();
            serviceCollection.AddSingleton<Services.IApiClient, Services.ApiClient>();
            serviceCollection.AddSingleton<Services.IOrderProcessingService, Services.OrderProcessingService>();

            var serviceProvider = serviceCollection.BuildServiceProvider();
            var orderProcessingService = serviceProvider.GetRequiredService<Services.IOrderProcessingService>();
            var loggerFromDi = serviceProvider.GetRequiredService<ILogger<Program>>();

            var noteFiles = Directory.GetFiles(dataDir, filePattern);
            if (noteFiles.Length == 0)
            {
                loggerFromDi.LogError($"No {filePattern} files found in '{dataDir}'. Exiting.");
                return 1;
            }

            foreach (var noteFile in noteFiles)
            {
                orderProcessingService.ProcessOrderAsync(noteFile, apiUrl).GetAwaiter().GetResult();
            }

            return 0;
        }
    }
}
