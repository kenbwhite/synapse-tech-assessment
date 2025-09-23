using Microsoft.VisualStudio.TestTools.UnitTesting;
using Synapse.SignalBoosterExample.Models;
using Synapse.SignalBoosterExample.Services;
using Shouldly;
using System.Text.Json;

namespace SignalBooster.Tests
{
    [TestClass]
    public class DmeOrderJsonSerializerTests
    {
        [TestMethod]
        public void Serialize_ShouldOutputExpectedJson_WithAllFields()
        {
            var order = new DmeOrder
            {
                DeviceType = "CPAP",
                Mask = "Full Face Mask",
                AddOns = new[] { "Heated Humidifier" },
                Qualifier = "AHI > 15",
                Provider = "Dr. Smith",
                Liters = "2 L",
                Usage = "nocturnal"
            };
            var serializer = new DmeOrderJsonSerializer();
            var json = serializer.Serialize(order);

            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            root.GetProperty("deviceType").GetString().ShouldBe("CPAP");
            root.GetProperty("mask").GetString().ShouldBe("Full Face Mask");
            root.GetProperty("addOns")[0].GetString().ShouldBe("Heated Humidifier");
            root.GetProperty("qualifier").GetString().ShouldBe("AHI > 15");
            root.GetProperty("provider").GetString().ShouldBe("Dr. Smith");
            root.GetProperty("liters").GetString().ShouldBe("2 L");
            root.GetProperty("usage").GetString().ShouldBe("nocturnal");
        }

        [TestMethod]
        public void Serialize_ShouldOmitNulls_AndFormatIndented()
        {
            var order = new DmeOrder
            {
                DeviceType = "Oxygen Tank",
                AddOns = null,
                Qualifier = null,
                Provider = "Dr. Jones",
                Liters = "3 L",
                Usage = null
            };
            var serializer = new DmeOrderJsonSerializer();
            var json = serializer.Serialize(order);

            json.ShouldContain("Oxygen Tank");
            json.ShouldContain("Dr. Jones");
            json.ShouldContain("3 L");
            json.ShouldNotContain("addOns");
            json.ShouldNotContain("qualifier");
            json.ShouldNotContain("usage");
            json.ShouldContain("\n"); // Indented
        }
    }
}
