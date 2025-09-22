using System;
using System.IO;

namespace Synapse.SignalBoosterExample.Services
{
    public class FileNoteReader : INoteReader
    {
        private readonly string _filePath;

        public FileNoteReader(string filePath)
        {
            _filePath = filePath;
        }

        public string ReadNote()
        {
            if (!File.Exists(_filePath))
            {
                Console.WriteLine($"File not found: {_filePath}");
                throw new FileNotFoundException($"File not found: {_filePath}", _filePath);
            }
            try
            {
                return File.ReadAllText(_filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not read file: {_filePath}. Error: {ex.Message}");
                throw new IOException($"Could not read file: {_filePath}", ex);
            }
        }
    }
}