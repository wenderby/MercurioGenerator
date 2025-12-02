using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Elumen
{
    [TestClass]
    public class ContextElumenTest
    {
        [TestMethod]
        public void ContextElumen_Properties_SetCorrectly()
        {
            // Arrange
            var contextElumen = new ContextElumen.ContextElumen
            {
                originSystem = "System1",
                timestamp = "2024-12-10T12:00:00",
                traceId = "trace_123"
            };

            // Act & Assert
            Assert.AreEqual("System1", contextElumen.originSystem);
            Assert.AreEqual("2024-12-10T12:00:00", contextElumen.timestamp);
            Assert.AreEqual("trace_123", contextElumen.traceId);
        }

        [TestMethod]
        public void ContextElumen_Properties_DefaultInitialization()
        {
            // Arrange
            var contextElumen = new ContextElumen.ContextElumen();

            // Act & Assert
            Assert.IsNull(contextElumen.originSystem);
            Assert.IsNull(contextElumen.timestamp);
            Assert.IsNull(contextElumen.traceId);
        }
    }
}
