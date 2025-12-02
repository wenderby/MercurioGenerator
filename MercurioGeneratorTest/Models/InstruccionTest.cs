using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models
{
    [TestClass]
    public class InstruccionTest
    {
        [TestMethod]
        public void Instruccion_Properties_SetCorrectly()
        {
            // Arrange
            var instruccion = new Instruccion.Instruccion
            {
                IdInstruccion = 1,
                IdSolicitud = 1001,
                Linea = 10,
                Archivo = "archivo.txt",
                IdEstatus = 2,
                Observaciones = "Observaciones de prueba",
                IdTipoError = 3,
                FechaCreacion = "2024-12-10",
                FechaCambio = "2024-12-11",
                Parametro01 = "Valor01",
                Parametro02 = "Valor02",
                Parametro03 = "Valor03",
                Parametro04 = "Valor04",
                Parametro05 = "Valor05",
                Parametro06 = "Valor06",
                Parametro07 = "Valor07",
                Parametro08 = "Valor08",
                Parametro09 = "Valor09",
                Parametro10 = "Valor10",
                Parametro11 = "Valor11",
                Parametro12 = "Valor12",
                Parametro13 = "Valor13",
                Parametro14 = "Valor14",
                Parametro15 = "Valor15",
                Parametro16 = "Valor16",
                Parametro17 = "Valor17",
                Parametro18 = "Valor18",
                Parametro19 = "Valor19",
                Parametro20 = "Valor20",
                IdTipoSolicitud = 5,
                IdTipoCopiado = 6,
                IdUsuario = 7,
                IdCampus = 8,
                Notificacion = 1,
                ClaveEstatus = "ClaveEstatus01",
                ClaveTipoError = "ClaveError01"
            };

            // Act & Assert
            Assert.AreEqual(1, instruccion.IdInstruccion);
            Assert.AreEqual(1001, instruccion.IdSolicitud);
            Assert.AreEqual(10, instruccion.Linea);
            Assert.AreEqual("archivo.txt", instruccion.Archivo);
            Assert.AreEqual(2, instruccion.IdEstatus);
            Assert.AreEqual("Observaciones de prueba", instruccion.Observaciones);
            Assert.AreEqual(3, instruccion.IdTipoError);
            Assert.AreEqual("2024-12-10", instruccion.FechaCreacion);
            Assert.AreEqual("2024-12-11", instruccion.FechaCambio);
            Assert.AreEqual("Valor01", instruccion.Parametro01);
            Assert.AreEqual("Valor02", instruccion.Parametro02);
            Assert.AreEqual("Valor03", instruccion.Parametro03);
            Assert.AreEqual("Valor04", instruccion.Parametro04);
            Assert.AreEqual("Valor05", instruccion.Parametro05);
            Assert.AreEqual("Valor06", instruccion.Parametro06);
            Assert.AreEqual("Valor07", instruccion.Parametro07);
            Assert.AreEqual("Valor08", instruccion.Parametro08);
            Assert.AreEqual("Valor09", instruccion.Parametro09);
            Assert.AreEqual("Valor10", instruccion.Parametro10);
            Assert.AreEqual("Valor11", instruccion.Parametro11);
            Assert.AreEqual("Valor12", instruccion.Parametro12);
            Assert.AreEqual("Valor13", instruccion.Parametro13);
            Assert.AreEqual("Valor14", instruccion.Parametro14);
            Assert.AreEqual("Valor15", instruccion.Parametro15);
            Assert.AreEqual("Valor16", instruccion.Parametro16);
            Assert.AreEqual("Valor17", instruccion.Parametro17);
            Assert.AreEqual("Valor18", instruccion.Parametro18);
            Assert.AreEqual("Valor19", instruccion.Parametro19);
            Assert.AreEqual("Valor20", instruccion.Parametro20);
            Assert.AreEqual(5, instruccion.IdTipoSolicitud);
            Assert.AreEqual(6, instruccion.IdTipoCopiado);
            Assert.AreEqual(7, instruccion.IdUsuario);
            Assert.AreEqual(8, instruccion.IdCampus);
            Assert.AreEqual(1, instruccion.Notificacion);
            Assert.AreEqual("ClaveEstatus01", instruccion.ClaveEstatus);
            Assert.AreEqual("ClaveError01", instruccion.ClaveTipoError);
        }

        [TestMethod]
        public void Instruccion_SettingNullValues_ShouldNotThrowError()
        {
            // Arrange
            var instruccion = new Instruccion.Instruccion
            {
                IdInstruccion = 1,
                IdSolicitud = 1001,
                Linea = 10,
                Archivo = null,  // Null value test
                IdEstatus = 2,
                Observaciones = null,  // Null value test
                FechaCreacion = null,  // Null value test
                FechaCambio = null,  // Null value test
            };

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                var archivo = instruccion.Archivo;  // Null value should not throw exception
                var observaciones = instruccion.Observaciones;  // Null value should not throw exception
            }
            catch
            {
                exceptionThrown = true;
            }

            Assert.IsFalse(exceptionThrown, "An exception was thrown when it shouldn't have been.");
        }
    }
}
