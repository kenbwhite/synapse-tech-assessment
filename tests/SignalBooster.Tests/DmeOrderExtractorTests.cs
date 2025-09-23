using Microsoft.VisualStudio.TestTools.UnitTesting;
using Synapse.SignalBoosterExample.Services;
using Synapse.SignalBoosterExample.Models;
using Shouldly;

namespace SignalBooster.Tests
{
    [TestClass]
    public class DmeOrderExtractorTests
    {
        [TestMethod]
        public void Extract_ShouldParseAllFields_FromSampleNote()
        {
            var note = "Dr. Smith prescribed a CPAP with full face mask and heated humidifier for John Doe. Qualifier: AHI > 15. Provider: Dr. Smith.";
            var extractor = new DmeOrderExtractor();
            var order = extractor.Extract(note);

            order.DeviceType.ShouldBe("CPAP");
            order.Mask.ShouldBe("Full Face Mask");
            order.AddOns.ShouldNotBeNull();
            order.AddOns.ShouldContain("Heated Humidifier");
            order.Qualifier.ShouldBe("AHI > 15");
            order.Provider.ShouldBe("Dr. Smith");
        }

        [TestMethod]
        public void Extract_ShouldReturnEmptyOrder_WhenNoteIsEmpty()
        {
            var extractor = new DmeOrderExtractor();
            var order = extractor.Extract("");
            order.DeviceType.ShouldBeNull();
            order.Mask.ShouldBeNull();
            order.AddOns.ShouldBeNull();
            order.Qualifier.ShouldBeNull();
            order.Provider.ShouldBeNull();
        }

        [TestMethod]
        public void Extract_ShouldHandleNasalMaskAndOxygen()
        {
            var note = "Patient needs oxygen with nasal mask. 2 liters per minute. Usage: nocturnal. Qualifier: O2 < 88%. Provider: Dr. Jones.";
            var extractor = new DmeOrderExtractor();
            var order = extractor.Extract(note);

            order.DeviceType.ShouldBe("Oxygen Tank");
            order.Mask.ShouldBe("Nasal Mask");
            order.AddOns.ShouldBeNull();
            order.Qualifier.ShouldBe("O2 < 88%");
            order.Provider.ShouldBe("Dr. Jones");
            order.Liters.ShouldBe("2 liters");
            order.Usage.ShouldBe("nocturnal");
        }
    }
}
