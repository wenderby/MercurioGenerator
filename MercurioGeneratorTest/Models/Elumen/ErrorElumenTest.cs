using ErrorElumen;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Elumen
{
    [TestClass]
    public class ErrorElumenTest
    {
        [TestMethod]
        public void ErrorElumen1_Properties_SetCorrectly()
        {
            // Arrange
            var descriptionArray = new DescripcionError[]
            {
                new DescripcionError { path = "/field1", message = "Invalid value" },
                new DescripcionError { path = "/field2", message = "Required field missing" }
            };

            var datosError = new DatosError1
            {
                code = "ERR001",
                description = descriptionArray
            };

            var metaData = new MetaData.MetaData(); // Suponiendo que MetaData.MetaData tiene un constructor por defecto.

            var errorElumen1 = new ErrorElumen1
            {
                error = datosError,
                metadata = metaData
            };

            // Act & Assert
            Assert.AreEqual("ERR001", errorElumen1.error.code);
            Assert.AreEqual(2, errorElumen1.error.description.Length);
            Assert.AreEqual("/field1", errorElumen1.error.description[0].path);
            Assert.AreEqual("Invalid value", errorElumen1.error.description[0].message);
        }

        [TestMethod]
        public void ErrorElumen2_Properties_SetCorrectly()
        {
            // Arrange
            var datosError = new DatosError2
            {
                code = "ERR002",
                description = "General error description"
            };

            var metaData = new MetaData.MetaData(); // Suponiendo que MetaData.MetaData tiene un constructor por defecto.

            var errorElumen2 = new ErrorElumen2
            {
                error = datosError,
                metadata = metaData
            };

            // Act & Assert
            Assert.AreEqual("ERR002", errorElumen2.error.code);
            Assert.AreEqual("General error description", errorElumen2.error.description);
        }
    }
}
