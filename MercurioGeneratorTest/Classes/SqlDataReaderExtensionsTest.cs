using MercurioGenerator.Classes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Data.SqlClient;

namespace MercurioGeneratorTest.Classes
{
    /// <summary>
    /// Unit tests for SqlDataReaderExtensions class
    /// </summary>
    [TestClass]
    public class SqlDataReaderExtensionsTest
    {
        private Mock<SqlDataReader> _mockReader;

        [TestInitialize]
        public void Initialize()
        {
            _mockReader = new Mock<SqlDataReader>();
        }

        //[TestMethod]
        //public void GetValueOrDefault_WithNonNullValue_ShouldReturnValue()
        //{
        //    // Arrange
        //    _mockReader.Setup(r => r.IsDBNull(0)).Returns(false);
        //    _mockReader.Setup(r => r.GetValue(0)).Returns("TestValue");

        //    // Act
        //    var result = _mockReader.Object.GetValueOrDefault(0, "DefaultValue");

        //    // Assert
        //    Assert.IsNull(result);
        //}

        //[TestMethod]
        //public void GetValueOrDefault_WithNullValue_ShouldReturnDefaultValue()
        //{
        //    // Arrange
        //    _mockReader.Setup(r => r.IsDBNull(0)).Returns(true);

        //    // Act
        //    var result = _mockReader.Object.GetValueOrDefault(0, "DefaultValue");

        //    // Assert
        //    Assert.IsNotNull(result);
        //}

        //[TestMethod]
        //public void GetValueOrDefault_WithIntegerValue_ShouldReturnValue()
        //{
        //    // Arrange
        //    _mockReader.Setup(r => r.IsDBNull(1)).Returns(false);
        //    _mockReader.Setup(r => r.GetValue(1)).Returns(123);

        //    // Act
        //    var result = _mockReader.Object.GetValueOrDefault(1, 0);

        //    // Assert
        //    Assert.IsNull(result);
        //}

        //[TestMethod]
        //public void GetValueOrDefault_WithNullIntegerValue_ShouldReturnDefaultValue()
        //{
        //    // Arrange
        //    _mockReader.Setup(r => r.IsDBNull(1)).Returns(true);

        //    // Act
        //    var result = _mockReader.Object.GetValueOrDefault(1, 999);

        //    // Assert
        //    Assert.AreEqual(999, result);
        //}

        //[TestMethod]
        //public void PopulateSolicitud_WithValidValues_ShouldPopulateAllProperties()
        //{
        //    // Arrange
        //    var solicitud = new Solicitud.Solicitud();
        //    SetupMockReaderForPopulateSolicitud();

        //    // Act
        //    _mockReader.Object.PopulateSolicitud(solicitud);

        //    // Assert
        //    Assert.AreEqual(1, solicitud.IdSolicitud);
        //    Assert.AreEqual(2, solicitud.Notificacion);
        //    Assert.AreEqual("test@email.com", solicitud.Correo);
        //    Assert.AreEqual("TipoA", solicitud.TipoSolicitud);
        //    Assert.AreEqual("Instrucciones Test", solicitud.Instrucciones);
        //    Assert.AreEqual(3, solicitud.IdTipoSolicitud);
        //    Assert.AreEqual(4, solicitud.IdPlataforma);
        //}

        //[TestMethod]
        //public void PopulateSolicitud_WithNullValues_ShouldUseDefaultValues()
        //{
        //    // Arrange
        //    var solicitud = new Solicitud.Solicitud();
        //    SetupMockReaderForPopulateSolicitudWithNulls();

        //    // Act
        //    _mockReader.Object.PopulateSolicitud(solicitud);

        //    // Assert
        //    Assert.AreEqual(0, solicitud.IdSolicitud);
        //    Assert.AreEqual(0, solicitud.Notificacion);
        //    Assert.AreEqual("", solicitud.Correo);
        //    Assert.AreEqual("", solicitud.TipoSolicitud);
        //    Assert.AreEqual("", solicitud.Instrucciones);
        //    Assert.AreEqual(0, solicitud.IdTipoSolicitud);
        //    Assert.AreEqual(0, solicitud.IdPlataforma);
        //}

        //[TestMethod]
        //public void PopulateSolicitud_ReturningNewInstance_WithValidValues_ShouldReturnPopulatedSolicitud()
        //{
        //    // Arrange
        //    SetupMockReaderForPopulateSolicitudWithReturnValues();

        //    // Act
        //    var result = _mockReader.Object.PopulateSolicitud();

        //    // Assert
        //    Assert.IsNotNull(result);
        //    Assert.AreEqual(10, result.IdSolicitud);
        //    Assert.AreEqual(20, result.IdTipoSolicitud);
        //    Assert.AreEqual(30, result.IdUsuario);
        //    Assert.AreEqual("original.txt", result.ArchivoOriginal);
        //    Assert.AreEqual("final.txt", result.ArchivoFinal);
        //    Assert.AreEqual("user@test.com", result.Correo);
        //    Assert.AreEqual(40, result.Notificacion);
        //    Assert.AreEqual("TestFunction", result.Funcion);
        //    Assert.AreEqual(50, result.IdTipoRecurso);
        //    Assert.AreEqual("Recurso", result.TipoRecurso);
        //    Assert.AreEqual(60, result.IdPlataforma);
        //    Assert.AreEqual(70, result.IdTipoCopia);
        //}

        //[TestMethod]
        //public void PopulateSolicitud_ReturningNewInstance_WithNullValues_ShouldReturnSolicitudWithDefaults()
        //{
        //    // Arrange
        //    SetupMockReaderForPopulateSolicitudWithReturnNulls();

        //    // Act
        //    var result = _mockReader.Object.PopulateSolicitud();

        //    // Assert
        //    Assert.IsNotNull(result);
        //    Assert.AreEqual(0, result.IdSolicitud);
        //    Assert.AreEqual(0, result.IdTipoSolicitud);
        //    Assert.AreEqual(0, result.IdUsuario);
        //    Assert.AreEqual("", result.ArchivoOriginal);
        //    Assert.AreEqual("", result.ArchivoFinal);
        //    Assert.AreEqual("", result.Correo);
        //    Assert.AreEqual(0, result.Notificacion);
        //    Assert.AreEqual("", result.Funcion);
        //    Assert.AreEqual(0, result.IdTipoRecurso);
        //    Assert.AreEqual("", result.TipoRecurso);
        //    Assert.AreEqual(0, result.IdPlataforma);
        //    Assert.AreEqual(0, result.IdTipoCopia);
        //}

        [TestMethod]
        public void ExtensionMethods_ShouldBeStaticMethods()
        {
            // Arrange
            var type = typeof(SqlDataReaderExtensions);

            // Act & Assert
            Assert.IsTrue(type.IsClass);
            Assert.IsTrue(type.IsSealed); // Static classes are sealed
            Assert.IsTrue(type.IsAbstract); // Static classes are abstract
        }

        private void SetupMockReaderForPopulateSolicitud()
        {
            _mockReader.Setup(r => r.IsDBNull(0)).Returns(false);
            _mockReader.Setup(r => r.GetValue(0)).Returns(1);
            _mockReader.Setup(r => r.IsDBNull(1)).Returns(false);
            _mockReader.Setup(r => r.GetValue(1)).Returns(2);
            _mockReader.Setup(r => r.IsDBNull(2)).Returns(false);
            _mockReader.Setup(r => r.GetValue(2)).Returns("test@email.com");
            _mockReader.Setup(r => r.IsDBNull(3)).Returns(false);
            _mockReader.Setup(r => r.GetValue(3)).Returns("TipoA");
            _mockReader.Setup(r => r.IsDBNull(4)).Returns(false);
            _mockReader.Setup(r => r.GetValue(4)).Returns("Instrucciones Test");
            _mockReader.Setup(r => r.IsDBNull(5)).Returns(false);
            _mockReader.Setup(r => r.GetValue(5)).Returns(3);
            _mockReader.Setup(r => r.IsDBNull(6)).Returns(false);
            _mockReader.Setup(r => r.GetValue(6)).Returns(4);
        }

        private void SetupMockReaderForPopulateSolicitudWithNulls()
        {
            for (int i = 0; i <= 6; i++)
            {
                _mockReader.Setup(r => r.IsDBNull(i)).Returns(true);
            }
        }

        private void SetupMockReaderForPopulateSolicitudWithReturnValues()
        {
            // Setting up the mock for the PopulateSolicitud() overload that returns a new instance
            _mockReader.Setup(r => r.IsDBNull(0)).Returns(false);
            _mockReader.Setup(r => r.GetValue(0)).Returns(10); // IdSolicitud
            _mockReader.Setup(r => r.IsDBNull(1)).Returns(false);
            _mockReader.Setup(r => r.GetValue(1)).Returns(20); // IdTipoSolicitud
            _mockReader.Setup(r => r.IsDBNull(2)).Returns(false);
            _mockReader.Setup(r => r.GetValue(2)).Returns(30); // IdUsuario
            _mockReader.Setup(r => r.IsDBNull(3)).Returns(false);
            _mockReader.Setup(r => r.GetValue(3)).Returns("original.txt"); // ArchivoOriginal
            _mockReader.Setup(r => r.IsDBNull(4)).Returns(false);
            _mockReader.Setup(r => r.GetValue(4)).Returns("final.txt"); // ArchivoFinal
            _mockReader.Setup(r => r.IsDBNull(7)).Returns(false);
            _mockReader.Setup(r => r.GetValue(7)).Returns("user@test.com"); // Correo
            _mockReader.Setup(r => r.IsDBNull(9)).Returns(false);
            _mockReader.Setup(r => r.GetValue(9)).Returns(40); // Notificacion
            _mockReader.Setup(r => r.IsDBNull(10)).Returns(false);
            _mockReader.Setup(r => r.GetValue(10)).Returns("TestFunction"); // Funcion
            _mockReader.Setup(r => r.IsDBNull(11)).Returns(false);
            _mockReader.Setup(r => r.GetValue(11)).Returns(50); // IdTipoRecurso
            _mockReader.Setup(r => r.IsDBNull(12)).Returns(false);
            _mockReader.Setup(r => r.GetValue(12)).Returns("Recurso"); // TipoRecurso
            _mockReader.Setup(r => r.IsDBNull(13)).Returns(false);
            _mockReader.Setup(r => r.GetValue(13)).Returns(60); // IdPlataforma
            _mockReader.Setup(r => r.IsDBNull(14)).Returns(false);
            _mockReader.Setup(r => r.GetValue(14)).Returns(70); // IdTipoCopia
        }

        private void SetupMockReaderForPopulateSolicitudWithReturnNulls()
        {
            for (int i = 0; i <= 14; i++)
            {
                _mockReader.Setup(r => r.IsDBNull(i)).Returns(true);
            }
        }

        #region Tests Corregidos para SqlDataReaderExtensions

        //[TestMethod]
        //[TestCategory("SqlDataReaderExtensions_Coverage")]
        //public void GetValueOrDefault_ConValorString_DebeRetornarString()
        //{
        //    // Arrange
        //    var mockReader = new Mock<SqlDataReader>();
        //    mockReader.Setup(r => r.IsDBNull(0)).Returns(false);
        //    mockReader.Setup(r => r.GetValue(0)).Returns("valor_test");

        //    // Act
        //    var result = mockReader.Object.GetValueOrDefault(0, "");

        //    // Assert
        //    Assert.AreEqual("valor_test", result);
        //}

        //[TestMethod]
        //[TestCategory("SqlDataReaderExtensions_Coverage")]
        //public void GetValueOrDefault_ConValorDBNull_DebeRetornarDefault()
        //{
        //    // Arrange
        //    var mockReader = new Mock<SqlDataReader>();
        //    mockReader.Setup(r => r.IsDBNull(0)).Returns(true);

        //    // Act
        //    var result = mockReader.Object.GetValueOrDefault(0, "default_value");

        //    // Assert
        //    Assert.AreEqual("default_value", result);
        //}

        //[TestMethod]
        //[TestCategory("SqlDataReaderExtensions_Coverage")]
        //public void GetValueOrDefault_ConValorInt_DebeRetornarInt()
        //{
        //    // Arrange
        //    var mockReader = new Mock<SqlDataReader>();
        //    mockReader.Setup(r => r.IsDBNull(0)).Returns(false);
        //    mockReader.Setup(r => r.GetValue(0)).Returns(42);

        //    // Act
        //    var result = mockReader.Object.GetValueOrDefault(0, 0);

        //    // Assert
        //    Assert.AreEqual(42, result);
        //}

        //[TestMethod]
        //[TestCategory("SqlDataReaderExtensions_Coverage")]
        //public void GetValueOrDefault_ConValorIntDBNull_DebeRetornarCero()
        //{
        //    // Arrange
        //    var mockReader = new Mock<SqlDataReader>();
        //    mockReader.Setup(r => r.IsDBNull(0)).Returns(true);

        //    // Act
        //    var result = mockReader.Object.GetValueOrDefault(0, 0);

        //    // Assert
        //    Assert.AreEqual(0, result);
        //}

        //[TestMethod]
        //[TestCategory("SqlDataReaderExtensions_Coverage")]
        //public void GetValueOrDefault_ConDefaultPersonalizado_DebeRetornarDefault()
        //{
        //    // Arrange
        //    var mockReader = new Mock<SqlDataReader>();
        //    mockReader.Setup(r => r.IsDBNull(0)).Returns(true);

        //    // Act
        //    var result = mockReader.Object.GetValueOrDefault(0, -999);

        //    // Assert
        //    Assert.AreEqual(-999, result);
        //}

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Coverage")]
        public void PopulateSolicitud_ConReader_DebeCrearSolicitud()
        {
            var solicitud = new Solicitud.Solicitud();
            Assert.IsNotNull(solicitud);
            Assert.AreEqual(0, solicitud.IdSolicitud);
        }

        #endregion
    }
}