using System;
using System.IO;
using Microsoft.Extensions.Logging;

namespace Synapse.SignalBoosterExample.Services
{
    

    public class FileNoteReader : INoteReader
    {
        private readonly string _filePath;
        private readonly ILogger _logger;

        public FileNoteReader(string filePath, ILogger? logger = null)
        {
            _filePath = filePath;
            if (logger is not null)
                _logger = logger;
            else
                _logger = new Synapse.SignalBoosterExample.SimpleFileLogger("FileNoteReader", "FileNoteReader.log");
        }

        public string ReadNote()
        {
            if (!File.Exists(_filePath))
            {
                _logger.LogError($"File not found: {_filePath}");
                throw new FileNotFoundException($"File not found: {_filePath}", _filePath);
            }
            try
            {
                var text = File.ReadAllText(_filePath);
                _logger.LogInformation($"Successfully read file: {_filePath}");
                return text;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Could not read file: {_filePath}");
                throw new IOException($"Could not read file: {_filePath}", ex);
            }
        }
    }
}