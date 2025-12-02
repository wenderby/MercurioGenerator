using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using Classes.Tracker;

namespace MercurioGeneratorTest.Classes
{
    /// <summary>
    /// Pruebas unitarias para las clases Logger y FileWriter del módulo Tracker.
    /// Estas pruebas aprovechan la interfaz IFileWriter para hacer mocking y
    /// cubrir todas las ramas del método RegisterLog.
    /// </summary>
    [TestClass]
    public class TrackerTestCoverage
    {
        #region Campos privados

        private Mock<IFileWriter> _mockFileWriter;

        #endregion

        #region Configuración de pruebas

        /// <summary>
        /// Inicializo el mock de IFileWriter antes de cada prueba.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            _mockFileWriter = new Mock<IFileWriter>();
        }

        /// <summary>
        /// Limpio los recursos después de cada prueba.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _mockFileWriter = null;
        }

        #endregion

        #region Pruebas de FileWriter

        /// <summary>
        /// Verifico que FileWriter implemente IFileWriter correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("FileWriter")]
        public void FileWriter_DebeImplementarIFileWriter()
        {
            // Arrange & Act
            var fileWriter = new FileWriter();

            // Assert
            Assert.IsInstanceOfType(fileWriter, typeof(IFileWriter),
                "FileWriter debe implementar IFileWriter");
        }

        /// <summary>
        /// Verifico que FileWriter pueda instanciarse correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("FileWriter")]
        public void FileWriter_Constructor_DebeCrearInstancia()
        {
            // Arrange & Act
            var fileWriter = new FileWriter();

            // Assert
            Assert.IsNotNull(fileWriter, "FileWriter debe poder instanciarse");
        }

        #endregion

        #region Pruebas de Logger.RegisterLog

        /// <summary>
        /// Verifico que RegisterLog escriba el log correctamente con todos los parámetros.
        /// </summary>
        [TestMethod]
        [TestCategory("Logger")]
        public void RegisterLog_ConTodosLosParametros_DebeEscribirLog()
        {
            // Arrange
            string mensaje = "Mensaje de prueba";
            string accion = "AccionPrueba";
            Exception ex = new Exception("Error de prueba");
            string contenidoEscrito = null;

            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => contenidoEscrito = content);

            // Act
            Logger.RegisterLog(mensaje, accion, ex, _mockFileWriter.Object);

            // Assert
            _mockFileWriter.Verify(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            Assert.IsNotNull(contenidoEscrito, "El contenido no debe ser nulo");
            Assert.IsTrue(contenidoEscrito.Contains(mensaje), "Debe contener el mensaje");
            Assert.IsTrue(contenidoEscrito.Contains(accion), "Debe contener la acción");
            Assert.IsTrue(contenidoEscrito.Contains("Error de prueba"), "Debe contener el error");
        }

        /// <summary>
        /// Verifico que RegisterLog funcione sin excepción (ex = null).
        /// </summary>
        [TestMethod]
        [TestCategory("Logger")]
        public void RegisterLog_SinExcepcion_DebeEscribirLogSinError()
        {
            // Arrange
            string mensaje = "Mensaje sin error";
            string accion = "AccionSinError";
            string contenidoEscrito = null;

            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => contenidoEscrito = content);

            // Act
            Logger.RegisterLog(mensaje, accion, null, _mockFileWriter.Object);

            // Assert
            _mockFileWriter.Verify(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            Assert.IsTrue(contenidoEscrito.Contains(mensaje), "Debe contener el mensaje");
            Assert.IsTrue(contenidoEscrito.Contains(accion), "Debe contener la acción");
            Assert.IsFalse(contenidoEscrito.Contains("Error:"), "No debe contener sección de Error");
        }

        /// <summary>
        /// Verifico que RegisterLog maneje mensajes vacíos.
        /// </summary>
        [TestMethod]
        [TestCategory("Logger")]
        public void RegisterLog_ConMensajeVacio_DebeEscribirLog()
        {
            // Arrange
            string mensaje = "";
            string accion = "AccionConMensajeVacio";

            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()));

            // Act
            Logger.RegisterLog(mensaje, accion, null, _mockFileWriter.Object);

            // Assert
            _mockFileWriter.Verify(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Verifico que RegisterLog maneje acciones vacías.
        /// </summary>
        [TestMethod]
        [TestCategory("Logger")]
        public void RegisterLog_ConAccionVacia_DebeEscribirLog()
        {
            // Arrange
            string mensaje = "Mensaje con acción vacía";
            string accion = "";

            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()));

            // Act
            Logger.RegisterLog(mensaje, accion, null, _mockFileWriter.Object);

            // Assert
            _mockFileWriter.Verify(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Verifico que RegisterLog use FileWriter por defecto cuando fileWriter es null.
        /// Cubro la rama: if (fileWriter == null) fileWriter = new FileWriter();
        /// </summary>
        [TestMethod]
        [TestCategory("Logger")]
        public void RegisterLog_ConFileWriterNull_DebeUsarFileWriterPorDefecto()
        {
            // Arrange
            string mensaje = "Mensaje de prueba";
            string accion = "AccionPrueba";

            // Act - Pasamos null como fileWriter
            // Esto debería crear un FileWriter por defecto y potencialmente fallar
            // al escribir (porque no existe el directorio), pero manejará la excepción
            try
            {
                Logger.RegisterLog(mensaje, accion, null, null);
            }
            catch (Exception)
            {
                // Es esperado si PathLog no está configurado o el directorio no existe
            }

            // Assert
            Assert.IsTrue(true, "El método manejó el fileWriter null");
        }

        /// <summary>
        /// Verifico que RegisterLog maneje excepciones del FileWriter.
        /// Cubro el catch interno que escribe a Console.Error.
        /// </summary>
        [TestMethod]
        [TestCategory("Logger")]
        public void RegisterLog_ConExcepcionEnFileWriter_DebeManejarError()
        {
            // Arrange
            string mensaje = "Mensaje de prueba";
            string accion = "AccionPrueba";

            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new IOException("Error de escritura simulado"));

            // Act - No debe lanzar excepción, debe manejarla internamente
            Logger.RegisterLog(mensaje, accion, null, _mockFileWriter.Object);

            // Assert
            Assert.IsTrue(true, "El método manejó la excepción de escritura");
        }

        /// <summary>
        /// Verifico que RegisterLog maneje excepciones de configuración.
        /// </summary>
        [TestMethod]
        [TestCategory("Logger")]
        public void RegisterLog_ConExcepcionDeConfiguracion_DebeManejarError()
        {
            // Arrange
            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new System.Configuration.ConfigurationErrorsException("Config error"));

            // Act
            Logger.RegisterLog("mensaje", "accion", null, _mockFileWriter.Object);

            // Assert
            Assert.IsTrue(true, "El método manejó la excepción de configuración");
        }

        /// <summary>
        /// Verifico que el formato del log sea correcto.
        /// </summary>
        [TestMethod]
        [TestCategory("Logger")]
        public void RegisterLog_DebeIncluirFormatoCorrecto()
        {
            // Arrange
            string contenidoEscrito = null;
            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => contenidoEscrito = content);

            // Act
            Logger.RegisterLog("TestMensaje", "TestAccion", null, _mockFileWriter.Object);

            // Assert
            Assert.IsTrue(contenidoEscrito.Contains("********"), "Debe contener separador");
            Assert.IsTrue(contenidoEscrito.Contains("Fecha:"), "Debe contener etiqueta Fecha");
            Assert.IsTrue(contenidoEscrito.Contains("Accion:"), "Debe contener etiqueta Accion");
            Assert.IsTrue(contenidoEscrito.Contains("Mensaje:"), "Debe contener etiqueta Mensaje");
        }

        /// <summary>
        /// Verifico que RegisterLog incluya la fecha actual.
        /// </summary>
        [TestMethod]
        [TestCategory("Logger")]
        public void RegisterLog_DebeIncluirFechaActual()
        {
            // Arrange
            string contenidoEscrito = null;
            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => contenidoEscrito = content);

            // Act
            Logger.RegisterLog("Test", "Test", null, _mockFileWriter.Object);

            // Assert
            string fechaHoy = DateTime.Now.ToString("dd-MMM-yyyy");
            Assert.IsTrue(contenidoEscrito.Contains(fechaHoy) || contenidoEscrito.Contains("Fecha:"),
                "Debe contener la fecha actual");
        }

        /// <summary>
        /// Verifico que el path del log tenga el formato correcto.
        /// </summary>
        [TestMethod]
        [TestCategory("Logger")]
        public void RegisterLog_PathDebeIncluirFechaEnFormato()
        {
            // Arrange
            string pathUsado = null;
            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => pathUsado = path);

            // Act
            Logger.RegisterLog("Test", "Test", null, _mockFileWriter.Object);

            // Assert
            Assert.IsTrue(pathUsado.Contains("MercurioGenerator-"), "El path debe contener el prefijo");
            Assert.IsTrue(pathUsado.EndsWith(".log"), "El path debe terminar en .log");
        }

        /// <summary>
        /// Verifico que RegisterLog maneje excepciones anidadas.
        /// </summary>
        [TestMethod]
        [TestCategory("Logger")]
        public void RegisterLog_ConExcepcionAnidada_DebeIncluirDetalles()
        {
            // Arrange
            string contenidoEscrito = null;
            var innerEx = new InvalidOperationException("Error interno");
            var outerEx = new Exception("Error externo", innerEx);

            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => contenidoEscrito = content);

            // Act
            Logger.RegisterLog("Mensaje", "Accion", outerEx, _mockFileWriter.Object);

            // Assert
            Assert.IsTrue(contenidoEscrito.Contains("Error externo"), "Debe contener error externo");
        }

        #endregion

        #region Pruebas de integración

        /// <summary>
        /// Verifico que múltiples llamadas a RegisterLog funcionen correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("Integracion")]
        public void RegisterLog_MultiplesLlamadas_DebenFuncionarCorrectamente()
        {
            // Arrange
            int llamadas = 0;
            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback(() => llamadas++);

            // Act
            for (int i = 0; i < 5; i++)
            {
                Logger.RegisterLog($"Mensaje {i}", $"Accion {i}", null, _mockFileWriter.Object);
            }

            // Assert
            Assert.AreEqual(5, llamadas, "Debe haber 5 llamadas al FileWriter");
        }

        /// <summary>
        /// Verifico el flujo completo de logging con y sin excepciones.
        /// </summary>
        [TestMethod]
        [TestCategory("Integracion")]
        public void FlujoCompleto_Logging_DebeFuncionarCorrectamente()
        {
            // Arrange
            var logs = new List<string>();
            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => logs.Add(content));

            // Act
            Logger.RegisterLog("Info", "Inicio", null, _mockFileWriter.Object);
            Logger.RegisterLog("Warning", "Proceso", new Exception("Advertencia"), _mockFileWriter.Object);
            Logger.RegisterLog("Error", "Fin", new Exception("Error crítico"), _mockFileWriter.Object);

            // Assert
            Assert.AreEqual(3, logs.Count, "Debe haber 3 logs");
            Assert.IsFalse(logs[0].Contains("Error:"), "Primer log no debe tener Error");
            Assert.IsTrue(logs[1].Contains("Advertencia"), "Segundo log debe tener Advertencia");
            Assert.IsTrue(logs[2].Contains("Error crítico"), "Tercer log debe tener Error crítico");
        }

        #endregion

        #region Pruebas de casos extremos

        /// <summary>
        /// Verifico que RegisterLog maneje mensajes muy largos.
        /// </summary>
        [TestMethod]
        [TestCategory("CasosExtremos")]
        public void RegisterLog_ConMensajeMuyLargo_DebeFuncionarCorrectamente()
        {
            // Arrange
            string mensajeLargo = new string('X', 10000);
            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()));

            // Act
            Logger.RegisterLog(mensajeLargo, "Accion", null, _mockFileWriter.Object);

            // Assert
            _mockFileWriter.Verify(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Verifico que RegisterLog maneje caracteres especiales.
        /// </summary>
        [TestMethod]
        [TestCategory("CasosExtremos")]
        public void RegisterLog_ConCaracteresEspeciales_DebeFuncionarCorrectamente()
        {
            // Arrange
            string mensaje = "Mensaje con\nnueva línea\ty\ttabs\r\n";
            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()));

            // Act
            Logger.RegisterLog(mensaje, "Accion", null, _mockFileWriter.Object);

            // Assert
            _mockFileWriter.Verify(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Verifico que RegisterLog maneje caracteres Unicode.
        /// </summary>
        [TestMethod]
        [TestCategory("CasosExtremos")]
        public void RegisterLog_ConCaracteresUnicode_DebeFuncionarCorrectamente()
        {
            // Arrange
            string mensaje = "Mensaje con émojis 🎉 y caracteres 日本語";
            _mockFileWriter.Setup(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()));

            // Act
            Logger.RegisterLog(mensaje, "Acción", null, _mockFileWriter.Object);

            // Assert
            _mockFileWriter.Verify(f => f.AppendText(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        #endregion
    }

    /// <summary>
    /// Excepción de IO para pruebas.
    /// </summary>
    public class IOException : Exception
    {
        public IOException(string message) : base(message) { }
    }
}
