using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Elumen
{
    [TestClass]
    public class MetaDataTest
    {
        [TestMethod]
        public void MetaData_Properties_SetCorrectly()
        {
            // Arrange
            var metaData = new MetaData.MetaData
            {
                context = new ContextElumen.ContextElumen
                {
                    originSystem = "System1",
                    timestamp = "2024-12-10T12:00:00",
                    traceId = "trace_123"
                }
            };

            // Act & Assert
            Assert.AreEqual("System1", metaData.context.originSystem);
            Assert.AreEqual("2024-12-10T12:00:00", metaData.context.timestamp);
            Assert.AreEqual("trace_123", metaData.context.traceId);
        }

        [TestMethod]
        public void MetaData_Properties_DefaultInitialization()
        {
            // Arrange
            var metaData = new MetaData.MetaData();

            // Act & Assert
            Assert.IsNull(metaData.context);
        }
    }
}
