using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models
{
    [TestClass]
    public class SolicitudTest
    {
        [TestMethod]
        public void Solicitud_Properties_SetCorrectly()
        {
            // Arrange
            var solicitud = new Solicitud.Solicitud
            {
                IdSolicitud = 1,
                IdTipoSolicitud = 2,
                IdTipoCopia = 3,
                IdUsuario = 4,
                IdCampus = 5,
                ArchivoOriginal = "archivo_original.pdf",
                ArchivoFinal = "archivo_final.pdf",
                Notificacion = 1,
                Guid = "123e4567-e89b-12d3-a456-426614174000",
                IdEstatus = 2,
                Observaciones = "Observación de prueba",
                IdTipoError = 0,
                FechaCreacion = "2024-12-10T10:00:00",
                FechaCambio = "2024-12-11T12:00:00",
                RutaArchivo = "/ruta/a/archivo",
                Correo = "usuario@dominio.com",
                Funcion = "función prueba",
                IdTipoRecurso = 1,
                TipoRecurso = "recurso tipo prueba",
                TipoSolicitud = "solicitud tipo prueba",
                Instrucciones = "Instrucciones de prueba",
                IdPlataforma = 3
            };

            // Act & Assert
            Assert.AreEqual(1, solicitud.IdSolicitud);
            Assert.AreEqual(2, solicitud.IdTipoSolicitud);
            Assert.AreEqual(3, solicitud.IdTipoCopia);
            Assert.AreEqual(4, solicitud.IdUsuario);
            Assert.AreEqual(5, solicitud.IdCampus);
            Assert.AreEqual("archivo_original.pdf", solicitud.ArchivoOriginal);
            Assert.AreEqual("archivo_final.pdf", solicitud.ArchivoFinal);
            Assert.AreEqual(1, solicitud.Notificacion);
            Assert.AreEqual("123e4567-e89b-12d3-a456-426614174000", solicitud.Guid);
            Assert.AreEqual(2, solicitud.IdEstatus);
            Assert.AreEqual("Observación de prueba", solicitud.Observaciones);
            Assert.AreEqual(0, solicitud.IdTipoError);
            Assert.AreEqual("2024-12-10T10:00:00", solicitud.FechaCreacion);
            Assert.AreEqual("2024-12-11T12:00:00", solicitud.FechaCambio);
            Assert.AreEqual("/ruta/a/archivo", solicitud.RutaArchivo);
            Assert.AreEqual("usuario@dominio.com", solicitud.Correo);
            Assert.AreEqual("función prueba", solicitud.Funcion);
            Assert.AreEqual(1, solicitud.IdTipoRecurso);
            Assert.AreEqual("recurso tipo prueba", solicitud.TipoRecurso);
            Assert.AreEqual("solicitud tipo prueba", solicitud.TipoSolicitud);
            Assert.AreEqual("Instrucciones de prueba", solicitud.Instrucciones);
            Assert.AreEqual(3, solicitud.IdPlataforma);
        }
    }
}
