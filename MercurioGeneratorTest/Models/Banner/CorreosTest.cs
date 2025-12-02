using Correos;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Banner
{
    [TestClass]
    public class CorreosTest
    {
        [TestMethod]
        public void Correos_Properties_SetCorrectly()
        {
            // Arrange
            var correo = new Correo
            {
                type = "email",
                id = "1",
                attributes = new AtributosCorreo
                {
                    tipoCorreo = "Personal",
                    comentario = "Correo personal",
                    correo = "usuario@correo.com",
                    activo = true,
                    disponibleWeb = true,
                    preferido = false,
                    fechaActividad = "2024-12-10"
                }
            };

            var correos = new Correos.Correos
            {
                data = new[] { correo }
            };

            // Act & Assert
            Assert.IsNotNull(correos.data);
            Assert.AreEqual(1, correos.data.Length);
            Assert.AreEqual("email", correos.data[0].type);
            Assert.AreEqual("1", correos.data[0].id);
            Assert.AreEqual("Personal", correos.data[0].attributes.tipoCorreo);
        }

        [TestMethod]
        public void ErroresCorreo_Properties_SetCorrectly()
        {
            // Arrange
            var errorCorreo = new ErrorCorreo
            {
                title = "Error",
                code = "400",
                detail = "Invalid request"
            };

            var erroresCorreo = new ErroresCorreo
            {
                errors = new[] { errorCorreo }
            };

            // Act & Assert
            Assert.IsNotNull(erroresCorreo.errors);
            Assert.AreEqual(1, erroresCorreo.errors.Length);
            Assert.AreEqual("Error", erroresCorreo.errors[0].title);
            Assert.AreEqual("400", erroresCorreo.errors[0].code);
            Assert.AreEqual("Invalid request", erroresCorreo.errors[0].detail);
        }
    }
}
