using Identificadores;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Banner
{
    [TestClass]
    public class IdentificadoresTest
    {
        [TestMethod]
        public void Identificadores_Properties_SetCorrectly()
        {
            // Arrange
            var identificador = new Identificador
            {
                type = "identificador",
                id = "123",
                attributes = new AtributosIdentificador
                {
                    arroba = "@usuario",
                    matricula = "A123456",
                    nomina = "N987654",
                    nombre = "Juan",
                    apellidoPaterno = "Pérez",
                    apellidoMaterno = "López",
                    fechaNacimiento = "1990-01-01"
                }
            };

            var identificadores = new Identificadores.Identificadores
            {
                data = new[] { identificador }
            };

            // Act & Assert
            Assert.IsNotNull(identificadores.data);
            Assert.AreEqual(1, identificadores.data.Length);
            Assert.AreEqual("identificador", identificadores.data[0].type);
            Assert.AreEqual("123", identificadores.data[0].id);
            Assert.AreEqual("@usuario", identificadores.data[0].attributes.arroba);
            Assert.AreEqual("Juan", identificadores.data[0].attributes.nombre);
            Assert.AreEqual("1990-01-01", identificadores.data[0].attributes.fechaNacimiento);
        }

        [TestMethod]
        public void ErroresIdentificador_Properties_SetCorrectly()
        {
            // Arrange
            var errorIdentificador = new ErrorIdentificador
            {
                item = new Item
                {
                    title = "Error",
                    code = "404",
                    datail = "Item not found"
                }
            };

            var erroresIdentificador = new ErroresIdentificador
            {
                errors = errorIdentificador
            };

            // Act & Assert
            Assert.IsNotNull(erroresIdentificador.errors);
            Assert.AreEqual("Error", erroresIdentificador.errors.item.title);
            Assert.AreEqual("404", erroresIdentificador.errors.item.code);
            Assert.AreEqual("Item not found", erroresIdentificador.errors.item.datail);
        }
    }
}
