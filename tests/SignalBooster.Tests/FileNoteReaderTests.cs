
using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shouldly;
using Synapse.SignalBoosterExample.Services;

namespace SignalBooster.Tests
{
    [TestClass]
    public class FileNoteReaderTests
    {

        private string? _tempFileName;
        private const string FallbackNote = "This is the fallback note.";

        [TestCleanup]
        public void Cleanup()
        {
            if (!string.IsNullOrEmpty(_tempFileName) && File.Exists(_tempFileName))
            {
                try { File.Delete(_tempFileName); } catch { /* ignore */ }
            }
        }

        [TestMethod]
        public void ReadNote_ReturnsFileContents_WhenFileExists()
        {
            var expected = "File note content.";
            _tempFileName = Path.GetTempFileName();
            File.WriteAllText(_tempFileName, expected);
            var reader = new FileNoteReader(_tempFileName);
            var result = reader.ReadNote();
            result.ShouldBe(expected);
        }

        [TestMethod]
        public void ReadNote_ThrowsFileNotFound_WhenFileMissing()
        {
            // Use a random file name that does not exist
            _tempFileName = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            var reader = new FileNoteReader(_tempFileName);
            Should.Throw<System.IO.FileNotFoundException>(() => reader.ReadNote());
        }

        [TestMethod]
        public void ReadNote_ThrowsIOException_WhenFileReadFails()
        {
            // Simulate a read failure by opening the file exclusively so it can't be read
            _tempFileName = Path.GetTempFileName();
            using (var fs = new System.IO.FileStream(_tempFileName, System.IO.FileMode.Open, System.IO.FileAccess.ReadWrite, System.IO.FileShare.None))
            {
                var reader = new FileNoteReader(_tempFileName);
                Should.Throw<System.IO.IOException>(() => reader.ReadNote());
            }
        }
    }
}
