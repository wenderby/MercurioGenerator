using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class ResultadoTest
    {
        [TestMethod]
        public void Resultado_Properties_SetCorrectly()
        {
            // Arrange
            var resultado = new Resultado.Resultado
            {
                created = "2024-12-10T10:00:00Z",
                restored = "2024-12-11T11:00:00Z",
                deleted = "2024-12-12T12:00:00Z",
                success = true
            };

            // Act & Assert
            Assert.AreEqual("2024-12-10T10:00:00Z", resultado.created);
            Assert.AreEqual("2024-12-11T11:00:00Z", resultado.restored);
            Assert.AreEqual("2024-12-12T12:00:00Z", resultado.deleted);
            Assert.IsTrue(resultado.success);
        }

        [TestMethod]
        public void Resultado_Properties_DefaultInitialization()
        {
            // Arrange
            var resultado = new Resultado.Resultado();

            // Act & Assert
            Assert.IsNull(resultado.created);
            Assert.IsNull(resultado.restored);
            Assert.IsNull(resultado.deleted);
            Assert.IsFalse(resultado.success);
        }
    }
}
