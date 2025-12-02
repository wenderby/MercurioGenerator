using Classes.Configuracions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MercurioGeneratorTest.Classes
{
    /// <summary>
    /// Unit tests for Configurations class
    /// </summary>
    [TestClass]
    public class ConfigurationsTest
    {
        [TestMethod]
        public void OpExitosa_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.OpExitosa;

            // Assert
            Assert.AreEqual("OP_EXITOSA", result);
        }

        [TestMethod]
        public void SisCourseId_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.SisCourseId;

            // Assert
            Assert.AreEqual("sis_course_id:", result);
        }

        [TestMethod]
        public void CourseId_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.CourseId;

            // Assert
            Assert.AreEqual(":course_id", result);
        }

        [TestMethod]
        public void UserId_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.UserId;

            // Assert
            Assert.AreEqual(":user_id", result);
        }

        [TestMethod]
        public void CreateFacultyEnrollment_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.CreateFacultyEnrollment;

            // Assert
            Assert.AreEqual("CreateFacultyEnrollment", result);
        }

        [TestMethod]
        public void Authorize_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.Authorize;

            // Assert
            Assert.AreEqual("Authorize", result);
        }

        [TestMethod]
        public void InvalidAction_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.InvalidAction;

            // Assert
            Assert.AreEqual("Invalid action", result);
        }

        [TestMethod]
        public void Error_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.Error;

            // Assert
            Assert.AreEqual("Error", result);
        }

        [TestMethod]
        public void ProcesaSolicitud_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.ProcesaSolicitud;

            // Assert
            Assert.AreEqual("ProcesaSolicitud", result);
        }

        [TestMethod]
        public void Validacion_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.Validacion;

            // Assert
            Assert.AreEqual("Validacion", result);
        }

        [TestMethod]
        public void Terminada_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.Terminada;

            // Assert
            Assert.AreEqual("Terminada", result);
        }

        [TestMethod]
        public void Archivo_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.Archivo;

            // Assert
            Assert.AreEqual("Archivo", result);
        }

        [TestMethod]
        public void GeneraArchivoCSV_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.GeneraArchivoCSV;

            // Assert
            Assert.AreEqual("GeneraArchivoCSV", result);
        }

        [TestMethod]
        public void GeneraArchivoTXT_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.GeneraArchivoTXT;

            // Assert
            Assert.AreEqual("GeneraArchivoTXT", result);
        }

        [TestMethod]
        public void UsernameInvalido_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.UsernameInvalido;

            // Assert
            Assert.AreEqual("UsernameInvalido", result);
        }

        [TestMethod]
        public void ProcesaCopiasCanvas_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.ProcesaCopiasCanvas;

            // Assert
            Assert.AreEqual("ProcesaCopiasCanvas", result);
        }

        [TestMethod]
        public void CopiaNoProcesada_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.CopiaNoProcesada;

            // Assert
            Assert.AreEqual("CopiaNoProcesada", result);
        }

        [TestMethod]
        public void Instruccion_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.Instruccion;

            // Assert
            Assert.AreEqual("La instrucción se procesó exitosamente", result);
        }

        [TestMethod]
        public void InstruccionValida_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.InstruccionValida;

            // Assert
            Assert.AreEqual("La instrucción es válida y será enviada a procesar", result);
        }

        [TestMethod]
        public void HtmlBodyHabilitacion_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.HtmlBodyHabilitacion;

            // Assert
            Assert.AreEqual("<p>Habilitación de Tecnologías de Información</br>Tecnológico de Monterrey</p>", result);
        }

        [TestMethod]
        public void ErrorCicloArchivos_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.ErrorCicloArchivos;

            // Assert
            Assert.AreEqual("Error durante el ciclo para generar archivos", result);
        }

        [TestMethod]
        public void Run_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.Run;

            // Assert
            Assert.AreEqual("Run", result);
        }

        [TestMethod]
        public void Tipos_ShouldReturnCorrectArray()
        {
            // Act
            var result = Configuracions.Tipos;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(4, result.Length);
            Assert.AreEqual("", result[0]);
            Assert.AreEqual("A", result[1]);
            Assert.AreEqual("B", result[2]);
            Assert.AreEqual("C", result[3]);
        }

        [TestMethod]
        public void InstruccionProcedadaConExito_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.InstruccionProcedadaConExito;

            // Assert
            Assert.AreEqual("La instrucción se procesó exitosamente (la eliminación de la unificación se verá reflejada en la siguiente corrida de inscripciones)", result);
        }

        [TestMethod]
        public void InstruccionProcedadaConExitoCorreo_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.InstruccionProcedadaConExitoCorreo;

            // Assert
            Assert.AreEqual("La instrucción se procesó exitosamente (el seguimiento de la migración se llevará por correo)", result);
        }

        [TestMethod]
        public void InstruccionProcedadaConExitoUnificacion_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.InstruccionProcedadaConExitoUnificacion;

            // Assert
            Assert.AreEqual("La instrucción se procesó exitosamente (la unificación se verá reflejada en la siguiente corrida de inscripciones)", result);
        }

        [TestMethod]
        public void ArchivoGenerado_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.ArchivoGenerado;

            // Assert
            Assert.AreEqual("Archivo generado exitosamente", result);
        }

        [TestMethod]
        public void PlataformaInvalida_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.PlataformaInvalida;

            // Assert
            Assert.AreEqual("Plataforma inválida", result);
        }

        [TestMethod]
        public void TipoSolicitudInvalida_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.TipoSolicitudInvalida;

            // Assert
            Assert.AreEqual("Tipo de solicitud inválido.", result);
        }

        [TestMethod]
        public void GeneraArchivoXml_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.GeneraArchivoXml;

            // Assert
            Assert.AreEqual("GeneraArchivoXML", result);
        }

        [TestMethod]
        public void GeneraArchivoTipoBxml_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.GeneraArchivoTipoBxml;

            // Assert
            Assert.AreEqual("GeneraArchivoTipoBXML", result);
        }

        [TestMethod]
        public void Token_ShouldReturnToken()
        {
            // Act
            var result = Configuracions.Token;

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Configuracions_ShouldBeStaticClass()
        {
            // Arrange
            var type = typeof(Configuracions);

            // Act & Assert
            Assert.IsTrue(type.IsClass);
            Assert.IsTrue(type.IsSealed); // Static classes are sealed
            Assert.IsTrue(type.IsAbstract); // Static classes are abstract
        }

        [TestMethod]
        public void EnviarNotificacion_ShouldReturnCorrectValue()
        {
            // Act
            var result = Configuracions.EnviarNotificacion;

            // Assert
            Assert.AreEqual("EnviarNotificacion", result);
        }

        [TestMethod]
        public void ConfigurationStrings_ShouldNotBeNull()
        {
            // Act & Assert
            Assert.IsNotNull(Configuracions.OpExitosa);
            Assert.IsNotNull(Configuracions.SisCourseId);
            Assert.IsNotNull(Configuracions.CourseId);
            Assert.IsNotNull(Configuracions.UserId);
            Assert.IsNotNull(Configuracions.CreateFacultyEnrollment);
            Assert.IsNotNull(Configuracions.Authorize);
            Assert.IsNotNull(Configuracions.InvalidAction);
            Assert.IsNotNull(Configuracions.Error);
            Assert.IsNotNull(Configuracions.ProcesaSolicitud);
            Assert.IsNotNull(Configuracions.Validacion);
            Assert.IsNotNull(Configuracions.Terminada);
            Assert.IsNotNull(Configuracions.Archivo);
            Assert.IsNotNull(Configuracions.GeneraArchivoCSV);
            Assert.IsNotNull(Configuracions.GeneraArchivoTXT);
            Assert.IsNotNull(Configuracions.UsernameInvalido);
            Assert.IsNotNull(Configuracions.ProcesaCopiasCanvas);
            Assert.IsNotNull(Configuracions.CopiaNoProcesada);
        }

        [TestMethod]
        public void ErrorMessages_ShouldNotBeNull()
        {
            // Act & Assert
            Assert.IsNotNull(Configuracions.ErrorCicloArchivos);
            Assert.IsNotNull(Configuracions.PlataformaInvalida);
            Assert.IsNotNull(Configuracions.TipoSolicitudInvalida);
        }
    }
}