using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Elumen
{
    [TestClass]
    public class DataElumenTest
    {
        [TestMethod]
        public void DataElumen_Properties_SetCorrectly()
        {
            // Arrange
            var dataElumen = new DataElumen.DataElumen
            {
                token = "abc123",
                id = "id_456"
            };

            // Act & Assert
            Assert.AreEqual("abc123", dataElumen.token);
            Assert.AreEqual("id_456", dataElumen.id);
        }

        [TestMethod]
        public void DataElumen_Properties_DefaultInitialization()
        {
            // Arrange
            var dataElumen = new DataElumen.DataElumen();

            // Act & Assert
            Assert.IsNull(dataElumen.token);
            Assert.IsNull(dataElumen.id);
        }
    }
}
