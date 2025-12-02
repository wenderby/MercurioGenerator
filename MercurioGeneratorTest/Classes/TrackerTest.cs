using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Configuration;
using Classes.Tracker;

namespace MercurioGeneratorTest.Classes
{
    [TestClass]
    public class TrackerTest
    {
        [TestMethod]
        public void RegisterLog_ShouldWriteLogCorrectly()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            var mensaje = "Test message";
            var accion = "Test action";
            var exception = new Exception("Test exception");

            // Capturar el contenido real que se escribe
            string capturedPath = null;
            string capturedContent = null;

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) =>
                {
                    capturedPath = path;
                    capturedContent = content;
                });

            // Act
            Logger.RegisterLog(mensaje, accion, exception, mockFileWriter.Object);

            // Assert - Verificar que se llamó al método
            mockFileWriter.Verify(writer =>
                writer.AppendText(It.IsAny<string>(), It.IsAny<string>()),
                Times.Once,
                "AppendText debe ser llamado exactamente una vez");

            // Assert - Verificar contenido
            Assert.IsNotNull(capturedContent, "El contenido no debe ser null");
            Assert.IsTrue(capturedContent.Contains(mensaje),
                $"El contenido debe contener el mensaje '{mensaje}'. Contenido real: {capturedContent}");
            Assert.IsTrue(capturedContent.Contains(accion),
                $"El contenido debe contener la acción '{accion}'. Contenido real: {capturedContent}");

            // La excepción puede aparecer como "Test exception" o "System.Exception: Test exception"
            Assert.IsTrue(capturedContent.Contains("Test exception") || capturedContent.Contains(exception.Message),
                $"El contenido debe contener información de la excepción. Contenido real: {capturedContent}");

            // Assert - Verificar path
            Assert.IsNotNull(capturedPath, "El path no debe ser null");
            Assert.IsTrue(capturedPath.Contains("MercurioGenerator"),
                $"El path debe contener 'MercurioGenerator'. Path real: {capturedPath}");
            Assert.IsTrue(capturedPath.EndsWith(".log"),
                $"El path debe terminar en .log. Path real: {capturedPath}");
        }

        [TestMethod]
        public void RegisterLog_ShouldHandleNullException()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            var mensaje = "Test message";
            var accion = "Test action";

            string capturedContent = null;

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) =>
                {
                    capturedContent = content;
                });

            // Act
            Logger.RegisterLog(mensaje, accion, null, mockFileWriter.Object);

            // Assert - Verificar que se llamó
            mockFileWriter.Verify(writer =>
                writer.AppendText(It.IsAny<string>(), It.IsAny<string>()),
                Times.Once);

            // Assert - Verificar contenido
            Assert.IsNotNull(capturedContent, "El contenido no debe ser null");
            Assert.IsTrue(capturedContent.Contains(mensaje),
                $"El contenido debe contener el mensaje. Contenido: {capturedContent}");
            Assert.IsTrue(capturedContent.Contains(accion),
                $"El contenido debe contener la acción. Contenido: {capturedContent}");

            // Con null exception, no debe haber línea de Error
            // Nota: Dependiendo de la implementación, puede o no incluir "Error:"
            // Verificamos que NO contenga un mensaje de excepción específico
            Assert.IsFalse(capturedContent.Contains("System.Exception"),
                "No debe contener 'System.Exception' cuando la excepción es null");
        }

        [TestMethod]
        public void RegisterLog_ShouldIncludeDateInContent()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedContent = null;

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog("mensaje", "accion", null, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains("Fecha:") || capturedContent.Contains(DateTime.Now.Year.ToString()),
                "El contenido debe incluir información de fecha");
        }

        [TestMethod]
        public void RegisterLog_ShouldIncludeSeparatorLine()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedContent = null;

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog("mensaje", "accion", null, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains("***") || capturedContent.Contains("---") || capturedContent.Contains("==="),
                "El contenido debe incluir línea separadora");
        }

        [TestMethod]
        public void RegisterLog_PathShouldContainCurrentDate()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            string capturedPath = null;
            string expectedDatePart = DateTime.Now.ToString("yyyyMMdd");

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedPath = path);

            // Act
            Logger.RegisterLog("mensaje", "accion", null, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedPath);
            Assert.IsTrue(capturedPath.Contains(expectedDatePart),
                $"El path debe contener la fecha actual ({expectedDatePart}). Path real: {capturedPath}");
        }

        [TestMethod]
        public void RegisterLog_ShouldHandleEmptyMessage()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();

            // Act & Assert - No debe lanzar excepción
            Logger.RegisterLog("", "accion", null, mockFileWriter.Object);

            mockFileWriter.Verify(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [TestMethod]
        public void RegisterLog_ShouldHandleEmptyAction()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();

            // Act & Assert - No debe lanzar excepción
            Logger.RegisterLog("mensaje", "", null, mockFileWriter.Object);

            mockFileWriter.Verify(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [TestMethod]
        public void RegisterLog_ShouldHandleSpecialCharactersInMessage()
        {
            // Arrange
            var mockFileWriter = new Mock<IFileWriter>();
            var specialMessage = "Mensaje con caracteres especiales: áéíóú ñ <>&\"'";
            string capturedContent = null;

            mockFileWriter
                .Setup(w => w.AppendText(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedContent = content);

            // Act
            Logger.RegisterLog(specialMessage, "accion", null, mockFileWriter.Object);

            // Assert
            Assert.IsNotNull(capturedContent);
            Assert.IsTrue(capturedContent.Contains(specialMessage),
                "Debe preservar caracteres especiales en el mensaje");
        }
    }
}