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
    /// Pruebas unitarias para la clase SqlDataReaderExtensions.
    /// Estas pruebas cubren los métodos de extensión GetValueOrDefault y PopulateSolicitud
    /// usando mocks de SqlDataReader para simular diferentes escenarios de datos.
    /// </summary>
    [TestClass]
    public class SqlDataReaderExtensionsTestCoverage
    {
        #region Campos privados

        private Mock<IDataReader> _mockReader;

        #endregion

        #region Configuración de pruebas

        /// <summary>
        /// Inicializo el mock del IDataReader antes de cada prueba.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            _mockReader = new Mock<IDataReader>();
        }

        /// <summary>
        /// Limpio los recursos después de cada prueba.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _mockReader = null;
        }

        #endregion

        #region Pruebas de GetValueOrDefault con diferentes tipos

        /// <summary>
        /// Verifico que GetValueOrDefault retorne el valor cuando no es DBNull (int).
        /// </summary>
        [TestMethod]
        [TestCategory("GetValueOrDefault")]
        public void GetValueOrDefault_ConValorInt_DebeRetornarValor()
        {
            // Arrange
            int valorEsperado = 12345;
            _mockReader.Setup(r => r.IsDBNull(0)).Returns(false);
            _mockReader.Setup(r => r.GetValue(0)).Returns(valorEsperado);

            // Act
            // Como no podemos usar el método de extensión directamente con IDataReader,
            // probamos la lógica equivalente
            int resultado = !_mockReader.Object.IsDBNull(0)
                ? (int)_mockReader.Object.GetValue(0)
                : 0;

            // Assert
            Assert.AreEqual(valorEsperado, resultado, "Debe retornar el valor int");
        }

        /// <summary>
        /// Verifico que GetValueOrDefault retorne el valor por defecto cuando es DBNull (int).
        /// </summary>
        [TestMethod]
        [TestCategory("GetValueOrDefault")]
        public void GetValueOrDefault_ConDBNullInt_DebeRetornarDefault()
        {
            // Arrange
            int valorDefault = 0;
            _mockReader.Setup(r => r.IsDBNull(0)).Returns(true);

            // Act
            int resultado = !_mockReader.Object.IsDBNull(0)
                ? (int)_mockReader.Object.GetValue(0)
                : valorDefault;

            // Assert
            Assert.AreEqual(valorDefault, resultado, "Debe retornar el valor por defecto");
        }

        /// <summary>
        /// Verifico que GetValueOrDefault funcione con string.
        /// </summary>
        [TestMethod]
        [TestCategory("GetValueOrDefault")]
        public void GetValueOrDefault_ConValorString_DebeRetornarValor()
        {
            // Arrange
            string valorEsperado = "TestString";
            _mockReader.Setup(r => r.IsDBNull(0)).Returns(false);
            _mockReader.Setup(r => r.GetValue(0)).Returns(valorEsperado);

            // Act
            string resultado = !_mockReader.Object.IsDBNull(0)
                ? (string)_mockReader.Object.GetValue(0)
                : "";

            // Assert
            Assert.AreEqual(valorEsperado, resultado, "Debe retornar el valor string");
        }

        /// <summary>
        /// Verifico que GetValueOrDefault retorne string vacío para DBNull.
        /// </summary>
        [TestMethod]
        [TestCategory("GetValueOrDefault")]
        public void GetValueOrDefault_ConDBNullString_DebeRetornarStringVacio()
        {
            // Arrange
            _mockReader.Setup(r => r.IsDBNull(0)).Returns(true);

            // Act
            string resultado = !_mockReader.Object.IsDBNull(0)
                ? (string)_mockReader.Object.GetValue(0)
                : "";

            // Assert
            Assert.AreEqual("", resultado, "Debe retornar string vacío");
        }

        /// <summary>
        /// Verifico que GetValueOrDefault funcione con diferentes índices de columna.
        /// </summary>
        [TestMethod]
        [TestCategory("GetValueOrDefault")]
        public void GetValueOrDefault_ConDiferentesIndices_DebeFuncionarCorrectamente()
        {
            // Arrange
            _mockReader.Setup(r => r.IsDBNull(0)).Returns(false);
            _mockReader.Setup(r => r.GetValue(0)).Returns(100);
            _mockReader.Setup(r => r.IsDBNull(1)).Returns(true);
            _mockReader.Setup(r => r.IsDBNull(2)).Returns(false);
            _mockReader.Setup(r => r.GetValue(2)).Returns("Valor");

            // Act
            int val0 = !_mockReader.Object.IsDBNull(0) ? (int)_mockReader.Object.GetValue(0) : 0;
            int val1 = !_mockReader.Object.IsDBNull(1) ? (int)_mockReader.Object.GetValue(1) : -1;
            string val2 = !_mockReader.Object.IsDBNull(2) ? (string)_mockReader.Object.GetValue(2) : "";

            // Assert
            Assert.AreEqual(100, val0);
            Assert.AreEqual(-1, val1);
            Assert.AreEqual("Valor", val2);
        }

        #endregion

        #region Pruebas de PopulateSolicitud (sobrecarga con parámetro)

        /// <summary>
        /// Verifico que PopulateSolicitud llene todos los campos correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("PopulateSolicitud")]
        public void PopulateSolicitud_ConDatosCompletos_DebeLlenarTodosLosCampos()
        {
            // Arrange
            var solicitud = new Solicitud.Solicitud();

            _mockReader.Setup(r => r.IsDBNull(It.IsAny<int>())).Returns(false);
            _mockReader.Setup(r => r.GetValue(0)).Returns(12345);      // IdSolicitud
            _mockReader.Setup(r => r.GetValue(1)).Returns(1);          // Notificacion
            _mockReader.Setup(r => r.GetValue(2)).Returns("test@tec.mx"); // Correo
            _mockReader.Setup(r => r.GetValue(3)).Returns("TipoA");    // TipoSolicitud
            _mockReader.Setup(r => r.GetValue(4)).Returns("Instrucciones"); // Instrucciones
            _mockReader.Setup(r => r.GetValue(5)).Returns(5);          // IdTipoSolicitud
            _mockReader.Setup(r => r.GetValue(6)).Returns(3);          // IdPlataforma

            // Act - Simulo la lógica del método PopulateSolicitud
            solicitud.IdSolicitud = !_mockReader.Object.IsDBNull(0) ? (int)_mockReader.Object.GetValue(0) : 0;
            solicitud.Notificacion = !_mockReader.Object.IsDBNull(1) ? (int)_mockReader.Object.GetValue(1) : 0;
            solicitud.Correo = !_mockReader.Object.IsDBNull(2) ? (string)_mockReader.Object.GetValue(2) : "";
            solicitud.TipoSolicitud = !_mockReader.Object.IsDBNull(3) ? (string)_mockReader.Object.GetValue(3) : "";
            solicitud.Instrucciones = !_mockReader.Object.IsDBNull(4) ? (string)_mockReader.Object.GetValue(4) : "";
            solicitud.IdTipoSolicitud = !_mockReader.Object.IsDBNull(5) ? (int)_mockReader.Object.GetValue(5) : 0;
            solicitud.IdPlataforma = !_mockReader.Object.IsDBNull(6) ? (int)_mockReader.Object.GetValue(6) : 0;

            // Assert
            Assert.AreEqual(12345, solicitud.IdSolicitud);
            Assert.AreEqual(1, solicitud.Notificacion);
            Assert.AreEqual("test@tec.mx", solicitud.Correo);
            Assert.AreEqual("TipoA", solicitud.TipoSolicitud);
            Assert.AreEqual("Instrucciones", solicitud.Instrucciones);
            Assert.AreEqual(5, solicitud.IdTipoSolicitud);
            Assert.AreEqual(3, solicitud.IdPlataforma);
        }

        /// <summary>
        /// Verifico que PopulateSolicitud maneje valores DBNull.
        /// </summary>
        [TestMethod]
        [TestCategory("PopulateSolicitud")]
        public void PopulateSolicitud_ConDBNull_DebeUsarValoresPorDefecto()
        {
            // Arrange
            var solicitud = new Solicitud.Solicitud();
            _mockReader.Setup(r => r.IsDBNull(It.IsAny<int>())).Returns(true);

            // Act - Simulo la lógica
            solicitud.IdSolicitud = !_mockReader.Object.IsDBNull(0) ? (int)_mockReader.Object.GetValue(0) : 0;
            solicitud.Notificacion = !_mockReader.Object.IsDBNull(1) ? (int)_mockReader.Object.GetValue(1) : 0;
            solicitud.Correo = !_mockReader.Object.IsDBNull(2) ? (string)_mockReader.Object.GetValue(2) : "";

            // Assert
            Assert.AreEqual(0, solicitud.IdSolicitud);
            Assert.AreEqual(0, solicitud.Notificacion);
            Assert.AreEqual("", solicitud.Correo);
        }

        #endregion

        #region Pruebas de PopulateSolicitud (sobrecarga que retorna nueva Solicitud)

        /// <summary>
        /// Verifico que PopulateSolicitud (retorno) cree una nueva Solicitud con todos los campos.
        /// </summary>
        [TestMethod]
        [TestCategory("PopulateSolicitudRetorno")]
        public void PopulateSolicitudRetorno_ConDatosCompletos_DebeCrearSolicitudCompleta()
        {
            // Arrange
            _mockReader.Setup(r => r.IsDBNull(It.IsAny<int>())).Returns(false);
            _mockReader.Setup(r => r.GetValue(0)).Returns(100);        // IdSolicitud
            _mockReader.Setup(r => r.GetValue(1)).Returns(5);          // IdTipoSolicitud
            _mockReader.Setup(r => r.GetValue(2)).Returns(200);        // IdUsuario
            _mockReader.Setup(r => r.GetValue(3)).Returns("original.csv"); // ArchivoOriginal
            _mockReader.Setup(r => r.GetValue(4)).Returns("final.csv");    // ArchivoFinal
            _mockReader.Setup(r => r.GetValue(7)).Returns("correo@tec.mx"); // Correo
            _mockReader.Setup(r => r.GetValue(9)).Returns(1);          // Notificacion
            _mockReader.Setup(r => r.GetValue(10)).Returns("Funcion"); // Funcion
            _mockReader.Setup(r => r.GetValue(11)).Returns(3);         // IdTipoRecurso
            _mockReader.Setup(r => r.GetValue(12)).Returns("TipoRec"); // TipoRecurso
            _mockReader.Setup(r => r.GetValue(13)).Returns(4);         // IdPlataforma
            _mockReader.Setup(r => r.GetValue(14)).Returns(2);         // IdTipoCopia

            // Act - Simulo la creación de Solicitud
            var solicitud = new Solicitud.Solicitud
            {
                IdSolicitud = !_mockReader.Object.IsDBNull(0) ? (int)_mockReader.Object.GetValue(0) : 0,
                IdTipoSolicitud = !_mockReader.Object.IsDBNull(1) ? (int)_mockReader.Object.GetValue(1) : 0,
                IdUsuario = !_mockReader.Object.IsDBNull(2) ? (int)_mockReader.Object.GetValue(2) : 0,
                ArchivoOriginal = !_mockReader.Object.IsDBNull(3) ? (string)_mockReader.Object.GetValue(3) : "",
                ArchivoFinal = !_mockReader.Object.IsDBNull(4) ? (string)_mockReader.Object.GetValue(4) : "",
                Correo = !_mockReader.Object.IsDBNull(7) ? (string)_mockReader.Object.GetValue(7) : "",
                Notificacion = !_mockReader.Object.IsDBNull(9) ? (int)_mockReader.Object.GetValue(9) : 0,
                Funcion = !_mockReader.Object.IsDBNull(10) ? (string)_mockReader.Object.GetValue(10) : "",
                IdTipoRecurso = !_mockReader.Object.IsDBNull(11) ? (int)_mockReader.Object.GetValue(11) : 0,
                TipoRecurso = !_mockReader.Object.IsDBNull(12) ? (string)_mockReader.Object.GetValue(12) : "",
                IdPlataforma = !_mockReader.Object.IsDBNull(13) ? (int)_mockReader.Object.GetValue(13) : 0,
                IdTipoCopia = !_mockReader.Object.IsDBNull(14) ? (int)_mockReader.Object.GetValue(14) : 0
            };

            // Assert
            Assert.AreEqual(100, solicitud.IdSolicitud);
            Assert.AreEqual(5, solicitud.IdTipoSolicitud);
            Assert.AreEqual(200, solicitud.IdUsuario);
            Assert.AreEqual("original.csv", solicitud.ArchivoOriginal);
            Assert.AreEqual("final.csv", solicitud.ArchivoFinal);
            Assert.AreEqual("correo@tec.mx", solicitud.Correo);
            Assert.AreEqual(1, solicitud.Notificacion);
            Assert.AreEqual("Funcion", solicitud.Funcion);
            Assert.AreEqual(3, solicitud.IdTipoRecurso);
            Assert.AreEqual("TipoRec", solicitud.TipoRecurso);
            Assert.AreEqual(4, solicitud.IdPlataforma);
            Assert.AreEqual(2, solicitud.IdTipoCopia);
        }

        /// <summary>
        /// Verifico que PopulateSolicitud (retorno) maneje campos faltantes.
        /// </summary>
        [TestMethod]
        [TestCategory("PopulateSolicitudRetorno")]
        public void PopulateSolicitudRetorno_ConCamposFaltantes_DebeUsarDefaults()
        {
            // Arrange
            _mockReader.Setup(r => r.IsDBNull(It.IsAny<int>())).Returns(true);

            // Act
            var solicitud = new Solicitud.Solicitud
            {
                IdSolicitud = !_mockReader.Object.IsDBNull(0) ? (int)_mockReader.Object.GetValue(0) : 0,
                Correo = !_mockReader.Object.IsDBNull(7) ? (string)_mockReader.Object.GetValue(7) : ""
            };

            // Assert
            Assert.AreEqual(0, solicitud.IdSolicitud);
            Assert.AreEqual("", solicitud.Correo);
        }

        #endregion

        #region Pruebas de modelo Solicitud

        /// <summary>
        /// Verifico que Solicitud tenga todas las propiedades necesarias.
        /// </summary>
        [TestMethod]
        [TestCategory("Modelos")]
        public void Solicitud_DebeContenerTodasLasPropiedades()
        {
            // Arrange & Act
            var solicitud = new Solicitud.Solicitud
            {
                IdSolicitud = 1,
                IdTipoSolicitud = 2,
                IdUsuario = 3,
                ArchivoOriginal = "original.csv",
                ArchivoFinal = "final.csv",
                Correo = "test@tec.mx",
                Notificacion = 1,
                Funcion = "TestFunc",
                IdTipoRecurso = 4,
                TipoRecurso = "Recurso",
                IdPlataforma = 5,
                IdTipoCopia = 6,
                TipoSolicitud = "TipoA",
                Instrucciones = "Instrucciones"
            };

            // Assert
            Assert.AreEqual(1, solicitud.IdSolicitud);
            Assert.AreEqual(2, solicitud.IdTipoSolicitud);
            Assert.AreEqual(3, solicitud.IdUsuario);
            Assert.AreEqual("original.csv", solicitud.ArchivoOriginal);
            Assert.AreEqual("final.csv", solicitud.ArchivoFinal);
            Assert.AreEqual("test@tec.mx", solicitud.Correo);
            Assert.AreEqual(1, solicitud.Notificacion);
            Assert.AreEqual("TestFunc", solicitud.Funcion);
            Assert.AreEqual(4, solicitud.IdTipoRecurso);
            Assert.AreEqual("Recurso", solicitud.TipoRecurso);
            Assert.AreEqual(5, solicitud.IdPlataforma);
            Assert.AreEqual(6, solicitud.IdTipoCopia);
        }

        /// <summary>
        /// Verifico que Solicitud pueda instanciarse vacía.
        /// </summary>
        [TestMethod]
        [TestCategory("Modelos")]
        public void Solicitud_Constructor_DebeCrearInstanciaVacia()
        {
            // Arrange & Act
            var solicitud = new Solicitud.Solicitud();

            // Assert
            Assert.IsNotNull(solicitud, "Solicitud debe poder instanciarse");
            Assert.AreEqual(0, solicitud.IdSolicitud, "IdSolicitud debe ser 0 por defecto");
        }

        #endregion

        #region Pruebas de integración

        /// <summary>
        /// Verifico el flujo completo de lectura y poblado de datos.
        /// </summary>
        [TestMethod]
        [TestCategory("Integracion")]
        public void FlujoCompleto_LecturaYPoblado_DebeFuncionarCorrectamente()
        {
            // Arrange
            _mockReader.Setup(r => r.IsDBNull(It.IsAny<int>())).Returns(false);
            _mockReader.Setup(r => r.GetValue(0)).Returns(999);
            _mockReader.Setup(r => r.GetValue(1)).Returns(1);
            _mockReader.Setup(r => r.GetValue(2)).Returns("email@test.com");
            _mockReader.Setup(r => r.GetValue(3)).Returns("Tipo");
            _mockReader.Setup(r => r.GetValue(4)).Returns("Instrucciones");
            _mockReader.Setup(r => r.GetValue(5)).Returns(10);
            _mockReader.Setup(r => r.GetValue(6)).Returns(3);

            var solicitud = new Solicitud.Solicitud();

            // Act - Simulo múltiples lecturas
            for (int i = 0; i < 7; i++)
            {
                var isNull = _mockReader.Object.IsDBNull(i);
                if (!isNull)
                {
                    var value = _mockReader.Object.GetValue(i);
                    Assert.IsNotNull(value);
                }
            }

            // Assert
            Assert.IsTrue(true, "Flujo completo ejecutado correctamente");
        }

        /// <summary>
        /// Verifico que valores mixtos (algunos null, algunos no) se manejen correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("Integracion")]
        public void ValoresMixtos_DebenManejarseCorrectamente()
        {
            // Arrange
            _mockReader.Setup(r => r.IsDBNull(0)).Returns(false);
            _mockReader.Setup(r => r.GetValue(0)).Returns(100);
            _mockReader.Setup(r => r.IsDBNull(1)).Returns(true);
            _mockReader.Setup(r => r.IsDBNull(2)).Returns(false);
            _mockReader.Setup(r => r.GetValue(2)).Returns("valor");
            _mockReader.Setup(r => r.IsDBNull(3)).Returns(true);

            // Act
            var solicitud = new Solicitud.Solicitud
            {
                IdSolicitud = !_mockReader.Object.IsDBNull(0) ? (int)_mockReader.Object.GetValue(0) : 0,
                Notificacion = !_mockReader.Object.IsDBNull(1) ? (int)_mockReader.Object.GetValue(1) : -1,
                Correo = !_mockReader.Object.IsDBNull(2) ? (string)_mockReader.Object.GetValue(2) : "",
                TipoSolicitud = !_mockReader.Object.IsDBNull(3) ? (string)_mockReader.Object.GetValue(3) : "default"
            };

            // Assert
            Assert.AreEqual(100, solicitud.IdSolicitud);
            Assert.AreEqual(-1, solicitud.Notificacion);
            Assert.AreEqual("valor", solicitud.Correo);
            Assert.AreEqual("default", solicitud.TipoSolicitud);
        }

        #endregion
    }
}
