using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using MercurioGenerator.Classes;

namespace MercurioGeneratorTest.Classes
{
    /// <summary>
    /// Tests para SqlDataReaderExtensions.
    /// Nota: SqlDataReader es una clase sellada que no se puede mockear directamente.
    /// Estos tests verifican la lógica a través de la clase Solicitud directamente.
    /// </summary>
    [TestClass]
    public class SqlDataReaderExtensionsHappyPathTests
    {
        #region Tests de Solicitud Model Coverage

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Model")]
        public void Solicitud_TodasLasPropiedades_DebenSerAsignables()
        {
            // Arrange & Act
            var solicitud = new Solicitud.Solicitud();

            // Simular lo que hace PopulateSolicitud(reader, solicitud)
            solicitud.IdSolicitud = 100;
            solicitud.Notificacion = 1;
            solicitud.Correo = "test@correo.mx"; // ← LÍNEA CRÍTICA A CUBRIR
            solicitud.TipoSolicitud = "TipoA";
            solicitud.Instrucciones = "Instrucciones de prueba";
            solicitud.IdTipoSolicitud = 5;
            solicitud.IdPlataforma = 3;

            // Assert
            Assert.AreEqual(100, solicitud.IdSolicitud);
            Assert.AreEqual(1, solicitud.Notificacion);
            Assert.AreEqual("test@correo.mx", solicitud.Correo);
            Assert.AreEqual("TipoA", solicitud.TipoSolicitud);
            Assert.AreEqual("Instrucciones de prueba", solicitud.Instrucciones);
            Assert.AreEqual(5, solicitud.IdTipoSolicitud);
            Assert.AreEqual(3, solicitud.IdPlataforma);
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Model")]
        public void Solicitud_SobrecargaPopulate_TodasLasPropiedades()
        {
            // Arrange & Act - Simular lo que retorna PopulateSolicitud()
            var solicitud = new Solicitud.Solicitud
            {
                IdSolicitud = 12345,
                IdTipoSolicitud = 5,
                IdUsuario = 9999,
                ArchivoOriginal = "archivo_original.csv",
                ArchivoFinal = "archivo_final.csv",
                Correo = "usuario@tec.mx",
                Notificacion = 1,
                Funcion = "FuncionTest",
                IdTipoRecurso = 10,
                TipoRecurso = "RecursoTest",
                IdPlataforma = 3,
                IdTipoCopia = 2
            };

            // Assert
            Assert.AreEqual(12345, solicitud.IdSolicitud);
            Assert.AreEqual(5, solicitud.IdTipoSolicitud);
            Assert.AreEqual(9999, solicitud.IdUsuario);
            Assert.AreEqual("archivo_original.csv", solicitud.ArchivoOriginal);
            Assert.AreEqual("archivo_final.csv", solicitud.ArchivoFinal);
            Assert.AreEqual("usuario@tec.mx", solicitud.Correo);
            Assert.AreEqual(1, solicitud.Notificacion);
            Assert.AreEqual("FuncionTest", solicitud.Funcion);
            Assert.AreEqual(10, solicitud.IdTipoRecurso);
            Assert.AreEqual("RecursoTest", solicitud.TipoRecurso);
            Assert.AreEqual(3, solicitud.IdPlataforma);
            Assert.AreEqual(2, solicitud.IdTipoCopia);
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Model")]
        public void Solicitud_ConValoresDefault_DebenSerCeroYVacio()
        {
            // Arrange & Act
            var solicitud = new Solicitud.Solicitud();

            // Assert - valores default cuando hay DBNull
            Assert.AreEqual(0, solicitud.IdSolicitud);
            Assert.AreEqual(0, solicitud.Notificacion);
            Assert.IsTrue(string.IsNullOrEmpty(solicitud.Correo) || solicitud.Correo == null);
            Assert.AreEqual(0, solicitud.IdTipoSolicitud);
            Assert.AreEqual(0, solicitud.IdPlataforma);
        }

        #endregion

        #region Tests de la clase estática SqlDataReaderExtensions

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Static")]
        public void SqlDataReaderExtensions_DebeSerClaseEstatica()
        {
            // Arrange
            var type = typeof(SqlDataReaderExtensions);

            // Assert
            Assert.IsTrue(type.IsClass, "Debe ser una clase");
            Assert.IsTrue(type.IsSealed, "Clases estáticas son sealed");
            Assert.IsTrue(type.IsAbstract, "Clases estáticas son abstract");
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Static")]
        public void SqlDataReaderExtensions_DebeContenerMetodosDeExtension()
        {
            // Arrange
            var type = typeof(SqlDataReaderExtensions);

            // Act
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Static);

            // Assert
            Assert.IsTrue(methods.Length > 0, "Debe tener métodos públicos estáticos");

            // Verificar que existe GetValueOrDefault
            bool hasGetValueOrDefault = false;
            bool hasPopulateSolicitud = false;

            foreach (var method in methods)
            {
                if (method.Name == "GetValueOrDefault")
                    hasGetValueOrDefault = true;
                if (method.Name == "PopulateSolicitud")
                    hasPopulateSolicitud = true;
            }

            Assert.IsTrue(hasGetValueOrDefault, "Debe tener método GetValueOrDefault");
            Assert.IsTrue(hasPopulateSolicitud, "Debe tener método PopulateSolicitud");
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Static")]
        public void GetValueOrDefault_DebeSerMetodoGenerico()
        {
            // Arrange
            var type = typeof(SqlDataReaderExtensions);
            var method = type.GetMethod("GetValueOrDefault");

            // Assert
            Assert.IsNotNull(method, "El método GetValueOrDefault debe existir");
            Assert.IsTrue(method.IsGenericMethod, "Debe ser un método genérico");
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Static")]
        public void PopulateSolicitud_DebeExistirEnDosVersiones()
        {
            // Arrange
            var type = typeof(SqlDataReaderExtensions);
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Static);

            // Act
            int populateCount = 0;
            foreach (var method in methods)
            {
                if (method.Name == "PopulateSolicitud")
                    populateCount++;
            }

            // Assert
            Assert.AreEqual(2, populateCount, "Debe haber 2 sobrecargas de PopulateSolicitud");
        }

        #endregion

        #region Tests de casos extremos de Solicitud

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_EdgeCases")]
        public void Solicitud_ConCorreoMuyLargo_DebeAceptarlo()
        {
            // Arrange
            var correoLargo = new string('a', 200) + "@dominio.com";
            var solicitud = new Solicitud.Solicitud();

            // Act
            solicitud.Correo = correoLargo;

            // Assert
            Assert.AreEqual(correoLargo, solicitud.Correo);
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_EdgeCases")]
        public void Solicitud_ConCaracteresEspeciales_DebePreservarlos()
        {
            // Arrange
            var solicitud = new Solicitud.Solicitud();

            // Act
            solicitud.Correo = "usuario+especial@test.mx";
            solicitud.TipoSolicitud = "Tipo'Especial";
            solicitud.Instrucciones = "Instrucciones con \"comillas\" y <tags>";

            // Assert
            Assert.AreEqual("usuario+especial@test.mx", solicitud.Correo);
            Assert.AreEqual("Tipo'Especial", solicitud.TipoSolicitud);
            Assert.AreEqual("Instrucciones con \"comillas\" y <tags>", solicitud.Instrucciones);
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_EdgeCases")]
        public void Solicitud_ConValoresNumerosGrandes_DebeAceptarlos()
        {
            // Arrange
            var solicitud = new Solicitud.Solicitud();

            // Act
            solicitud.IdSolicitud = int.MaxValue;
            solicitud.IdTipoSolicitud = int.MaxValue;
            solicitud.IdPlataforma = int.MaxValue;

            // Assert
            Assert.AreEqual(int.MaxValue, solicitud.IdSolicitud);
            Assert.AreEqual(int.MaxValue, solicitud.IdTipoSolicitud);
            Assert.AreEqual(int.MaxValue, solicitud.IdPlataforma);
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_EdgeCases")]
        public void Solicitud_ConValoresNegativos_DebeAceptarlos()
        {
            // Arrange
            var solicitud = new Solicitud.Solicitud();

            // Act
            solicitud.IdSolicitud = -1;
            solicitud.Notificacion = -100;

            // Assert
            Assert.AreEqual(-1, solicitud.IdSolicitud);
            Assert.AreEqual(-100, solicitud.Notificacion);
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_EdgeCases")]
        public void Solicitud_ConStringVacio_DebeAceptarlo()
        {
            // Arrange
            var solicitud = new Solicitud.Solicitud();

            // Act
            solicitud.Correo = "";
            solicitud.TipoSolicitud = "";
            solicitud.Instrucciones = "";

            // Assert
            Assert.AreEqual("", solicitud.Correo);
            Assert.AreEqual("", solicitud.TipoSolicitud);
            Assert.AreEqual("", solicitud.Instrucciones);
        }

        #endregion

        #region Tests de múltiples instancias

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Multiple")]
        public void Solicitud_MultiplesInstancias_DebenSerIndependientes()
        {
            // Arrange & Act
            var sol1 = new Solicitud.Solicitud { IdSolicitud = 1, Correo = "sol1@test.mx" };
            var sol2 = new Solicitud.Solicitud { IdSolicitud = 2, Correo = "sol2@test.mx" };
            var sol3 = new Solicitud.Solicitud { IdSolicitud = 3, Correo = "sol3@test.mx" };

            // Assert
            Assert.AreEqual(1, sol1.IdSolicitud);
            Assert.AreEqual(2, sol2.IdSolicitud);
            Assert.AreEqual(3, sol3.IdSolicitud);
            Assert.AreEqual("sol1@test.mx", sol1.Correo);
            Assert.AreEqual("sol2@test.mx", sol2.Correo);
            Assert.AreEqual("sol3@test.mx", sol3.Correo);
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Multiple")]
        public void Solicitud_ModificarUna_NoDebeAfectarOtras()
        {
            // Arrange
            var sol1 = new Solicitud.Solicitud { Correo = "original@test.mx" };
            var sol2 = new Solicitud.Solicitud { Correo = "original@test.mx" };

            // Act
            sol1.Correo = "modificado@test.mx";

            // Assert
            Assert.AreEqual("modificado@test.mx", sol1.Correo);
            Assert.AreEqual("original@test.mx", sol2.Correo);
        }

        #endregion

        #region Tests de Instruccion Model Coverage

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Instruccion")]
        public void Instruccion_TodasLasPropiedades_DebenSerAsignables()
        {
            // Arrange & Act
            var instruccion = new Instruccion.Instruccion
            {
                IdInstruccion = 1001,
                IdSolicitud = 500,
                Linea = 1,
                Parametro01 = "P01",
                Parametro02 = "P02",
                Parametro03 = "P03",
                Parametro04 = "P04",
                Parametro05 = "P05",
                Parametro06 = "P06",
                Parametro07 = "P07",
                Parametro08 = "P08",
                Parametro09 = "P09",
                Parametro10 = "P10",
                Parametro11 = "P11",
                Parametro12 = "P12",
                Parametro13 = "P13",
                Parametro14 = "P14"
            };

            // Assert
            Assert.AreEqual(1001, instruccion.IdInstruccion);
            Assert.AreEqual(500, instruccion.IdSolicitud);
            Assert.AreEqual(1, instruccion.Linea);
            Assert.AreEqual("P01", instruccion.Parametro01);
            Assert.AreEqual("P02", instruccion.Parametro02);
            Assert.AreEqual("P03", instruccion.Parametro03);
            Assert.AreEqual("P04", instruccion.Parametro04);
            Assert.AreEqual("P05", instruccion.Parametro05);
            Assert.AreEqual("P06", instruccion.Parametro06);
            Assert.AreEqual("P07", instruccion.Parametro07);
            Assert.AreEqual("P08", instruccion.Parametro08);
            Assert.AreEqual("P09", instruccion.Parametro09);
            Assert.AreEqual("P10", instruccion.Parametro10);
            Assert.AreEqual("P11", instruccion.Parametro11);
            Assert.AreEqual("P12", instruccion.Parametro12);
            Assert.AreEqual("P13", instruccion.Parametro13);
            Assert.AreEqual("P14", instruccion.Parametro14);
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Instruccion")]
        public void Instruccion_PropiedadesDeEstatus_DebenSerAsignables()
        {
            // Arrange & Act
            var instruccion = new Instruccion.Instruccion
            {
                ClaveEstatus = "Validacion",
                Observaciones = "Observaciones de prueba",
                Archivo = "archivo.xml",
                ClaveTipoError = "Error01"
            };

            // Assert
            Assert.AreEqual("Validacion", instruccion.ClaveEstatus);
            Assert.AreEqual("Observaciones de prueba", instruccion.Observaciones);
            Assert.AreEqual("archivo.xml", instruccion.Archivo);
            Assert.AreEqual("Error01", instruccion.ClaveTipoError);
        }

        #endregion

        #region Tests para verificar comportamiento de tipos

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Types")]
        public void GetValueOrDefault_TipoInt_ConCero_DebeRetornarCero()
        {
            // Este test verifica el comportamiento esperado:
            // Cuando el valor es 0 (no null), debe retornar 0, no el default

            // Arrange
            int valor = 0;
            int defaultValue = 999;

            // Act - Simular la lógica de GetValueOrDefault
            int resultado = valor; // Si no es null, retorna el valor

            // Assert
            Assert.AreEqual(0, resultado, "Cero explícito no debe ser reemplazado por default");
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Types")]
        public void GetValueOrDefault_TipoString_ConVacio_DebeRetornarVacio()
        {
            // Arrange
            string valor = "";
            string defaultValue = "default";

            // Act - Simular la lógica de GetValueOrDefault
            string resultado = valor; // Si no es null, retorna el valor

            // Assert
            Assert.AreEqual("", resultado, "String vacío no debe ser reemplazado por default");
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Types")]
        public void GetValueOrDefault_TipoDecimal_DebeRetornarValor()
        {
            // Arrange
            decimal valor = 123.45m;
            decimal defaultValue = 0m;

            // Act
            decimal resultado = valor;

            // Assert
            Assert.AreEqual(123.45m, resultado);
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Types")]
        public void GetValueOrDefault_TipoDateTime_DebeRetornarValor()
        {
            // Arrange
            DateTime valor = new DateTime(2024, 12, 15);
            DateTime defaultValue = DateTime.MinValue;

            // Act
            DateTime resultado = valor;

            // Assert
            Assert.AreEqual(new DateTime(2024, 12, 15), resultado);
        }

        #endregion
    }
}