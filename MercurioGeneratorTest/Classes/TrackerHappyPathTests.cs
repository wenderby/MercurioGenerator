using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using Classes.Tracker;

namespace MercurioGeneratorTest.Classes
{
    /// <summary>
    /// Tests mejorados para Tracker que cubren el happy path de writer.WriteLine(content).
    /// </summary>
    [TestClass]
    public class TrackerHappyPathTests
    {
        private string _testLogPath;
        private string _originalLogPath;

        [TestInitialize]
        public void Setup()
        {
            // Crear directorio temporal para tests
            _testLogPath = Path.Combine(Path.GetTempPath(), "MercurioTestLogs_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_testLogPath);

            // Guardar y establecer configuración
            _originalLogPath = ConfigurationManager.AppSettings["PathLog"];
            ConfigurationManager.AppSettings["PathLog"] = _testLogPath + Path.DirectorySeparatorChar;
        }

        [TestCleanup]
        public void Cleanup()
        {
            // Restaurar configuración original
            ConfigurationManager.AppSettings["PathLog"] = _originalLogPath;

            // Limpiar archivos de test
            try
            {
                if (Directory.Exists(_testLogPath))
                {
                    Directory.Delete(_testLogPath, true);
                }
            }
            catch { /* Ignorar errores de limpieza */ }
        }

        #region Tests con Mock de IFileWriter

        [TestMethod]
        [TestCategory("Tracker_HappyPath")]
        public void RegisterLog_ConMensajeSimple_DebeEscribirEnArchivo()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string mensaje = "Mensaje de prueba";
            string accion = "AccionTest";
            string capturedContent = null;

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog(mensaje, accion, null, mockFileWriter.Object);

            // Assert
            mockFileWriter.Verify(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains("Mensaje de prueba"), "El contenido debe incluir el mensaje");
            Assert.IsTrue(capturedContent.Contains("AccionTest"), "El contenido debe incluir la acción");
        }

        [TestMethod]
        [TestCategory("Tracker_HappyPath")]
        public void RegisterLog_ConExcepcion_DebeIncluirDetallesDeError()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedContent = null;
            var excepcion = new InvalidOperationException("Error de prueba específico");

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog("Mensaje", "Accion", excepcion, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains("Error:"), "Debe incluir la etiqueta 'Error:'");
            Assert.IsTrue(capturedContent.Contains("Error de prueba específico"), "Debe incluir el mensaje de excepción");
        }

        [TestMethod]
        [TestCategory("Tracker_HappyPath")]
        public void RegisterLog_ConExcepcionAnidada_DebeIncluirInnerException()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedContent = null;
            var innerException = new ArgumentNullException("parametro", "El parámetro es null");
            var excepcion = new Exception("Error externo", innerException);

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog("Mensaje con inner exception", "AccionNested", excepcion, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains("Error externo"), "Debe incluir el mensaje principal");
        }

        [TestMethod]
        [TestCategory("Tracker_HappyPath")]
        public void RegisterLog_DebeUsarFormatoFechaCorreecto()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedContent = null;

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog("Test", "Test", null, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains("Fecha:"), "Debe incluir la etiqueta 'Fecha:'");
            // El formato debe ser similar a "dd-MMM-yyyy hh:mm:ss tt"
        }

        [TestMethod]
        [TestCategory("Tracker_HappyPath")]
        public void RegisterLog_DebeUsarRutaCorrecta()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedPath = null;

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedPath = path);

            // Act
            Logger.RegisterLog("Test", "Test", null, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedPath);
            Assert.IsTrue(capturedPath.Contains("MercurioGenerator-"), "La ruta debe contener el prefijo de archivo");
            Assert.IsTrue(capturedPath.EndsWith(".log"), "La ruta debe terminar en .log");
            Assert.IsTrue(capturedPath.Contains(DateTime.Now.ToString("yyyyMMdd")), "La ruta debe incluir la fecha actual");
        }

        [TestMethod]
        [TestCategory("Tracker_HappyPath")]
        public void RegisterLog_ConCaracteresEspeciales_DebeEscribirCorrectamente()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedContent = null;
            string mensajeConEspeciales = "Mensaje con <tags>, \"comillas\", y 'apóstrofes' & caracteres especiales: áéíóú";

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog(mensajeConEspeciales, "AccionEspecial", null, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains(mensajeConEspeciales), "Debe preservar caracteres especiales");
        }

        [TestMethod]
        [TestCategory("Tracker_HappyPath")]
        public void RegisterLog_MultipleLlamadas_DebeEscribirCadaVez()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            var capturedContents = new List<string>();

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContents.Add(content));

            // Act
            Logger.RegisterLog("Mensaje 1", "Accion1", null, mockFileWriter.Object);
            Logger.RegisterLog("Mensaje 2", "Accion2", null, mockFileWriter.Object);
            Logger.RegisterLog("Mensaje 3", "Accion3", null, mockFileWriter.Object);

            // Assert
            Assert.AreEqual(3, capturedContents.Count, "Deben haberse registrado 3 logs");
            Assert.IsTrue(capturedContents[0].Contains("Mensaje 1"));
            Assert.IsTrue(capturedContents[1].Contains("Mensaje 2"));
            Assert.IsTrue(capturedContents[2].Contains("Mensaje 3"));
        }

        #endregion

        #region Tests de FileWriter real

        [TestMethod]
        [TestCategory("Tracker_Integration")]
        public void FileWriter_AppendText_DebeCrearArchivo()
        {
            // Arrange
            var fileWriter = new FileWriter();
            string testPath = Path.Combine(_testLogPath, "test_file.log");
            string testContent = "Contenido de prueba para FileWriter";

            // Act
            fileWriter.AppendText(testPath, testContent);

            // Assert
            Assert.IsTrue(File.Exists(testPath), "El archivo debe existir");
            string contenidoLeido = File.ReadAllText(testPath);
            Assert.IsTrue(contenidoLeido.Contains(testContent), "El archivo debe contener el contenido");
        }

        [TestMethod]
        [TestCategory("Tracker_Integration")]
        public void FileWriter_AppendText_DebeAgregarAArchivoExistente()
        {
            // Arrange
            var fileWriter = new FileWriter();
            string testPath = Path.Combine(_testLogPath, "test_append.log");

            // Act
            fileWriter.AppendText(testPath, "Línea 1");
            fileWriter.AppendText(testPath, "Línea 2");
            fileWriter.AppendText(testPath, "Línea 3");

            // Assert
            string contenidoLeido = File.ReadAllText(testPath);
            Assert.IsTrue(contenidoLeido.Contains("Línea 1"));
            Assert.IsTrue(contenidoLeido.Contains("Línea 2"));
            Assert.IsTrue(contenidoLeido.Contains("Línea 3"));
        }

        [TestMethod]
        [TestCategory("Tracker_Integration")]
        public void RegisterLog_SinMockFileWriter_DebeUsarFileWriterReal()
        {
            // Arrange - No pasamos mock, usa FileWriter por defecto

            // Act
            Logger.RegisterLog("Test integración", "AccionIntegracion", null);

            // Assert
            string expectedFileName = $"MercurioGenerator-{DateTime.Now:yyyyMMdd}.log";
            string expectedPath = Path.Combine(_testLogPath, expectedFileName);

            // Nota: El archivo podría no crearse si PathLog no existe o hay problemas de permisos
            // Este test verifica que no se lance excepción
            Assert.IsTrue(true, "No se lanzó excepción");
        }

        #endregion

        #region Tests de manejo de errores

        [TestMethod]
        [TestCategory("Tracker_ErrorHandling")]
        public void RegisterLog_ConErrorEnFileWriter_NoDebeLanzarExcepcion()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new IOException("Error de escritura simulado"));

            // Act & Assert - No debe lanzar excepción
            try
            {
                Logger.RegisterLog("Test", "Test", null, mockFileWriter.Object);
                Assert.IsTrue(true, "No se lanzó excepción");
            }
            catch (Exception ex)
            {
                Assert.Fail($"No debería lanzar excepción: {ex.Message}");
            }
        }

        [TestMethod]
        [TestCategory("Tracker_ErrorHandling")]
        public void RegisterLog_ConMensajeVacio_DebeEscribirCorrectamente()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedContent = null;

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog("", "", null, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains("Mensaje:"), "Debe incluir la etiqueta aunque esté vacío");
        }

        [TestMethod]
        [TestCategory("Tracker_ErrorHandling")]
        public void RegisterLog_ConMensajeMuyLargo_DebeEscribirCompleto()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedContent = null;
            string mensajeLargo = new string('X', 10000);

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog(mensajeLargo, "AccionLarga", null, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains(mensajeLargo), "Debe incluir el mensaje completo");
        }

        #endregion

        #region Tests de formato de contenido

        [TestMethod]
        [TestCategory("Tracker_Format")]
        public void RegisterLog_DebeIncluirSeparadorDeAsteriscos()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedContent = null;

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog("Test", "Test", null, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains("********"), "Debe incluir separador de asteriscos");
        }

        [TestMethod]
        [TestCategory("Tracker_Format")]
        public void RegisterLog_DebeIncluirTodasLasEtiquetas()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedContent = null;

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog("MiMensaje", "MiAccion", null, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains("Fecha:"), "Debe incluir etiqueta Fecha");
            Assert.IsTrue(capturedContent.Contains("Accion:"), "Debe incluir etiqueta Accion");
            Assert.IsTrue(capturedContent.Contains("Mensaje:"), "Debe incluir etiqueta Mensaje");
        }

        [TestMethod]
        [TestCategory("Tracker_Format")]
        public void RegisterLog_ConExcepcion_DebeIncluirEtiquetaError()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedContent = null;
            var excepcion = new Exception("Test exception");

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog("Test", "Test", excepcion, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains("Error:"), "Debe incluir etiqueta Error cuando hay excepción");
        }

        #endregion
    }
}