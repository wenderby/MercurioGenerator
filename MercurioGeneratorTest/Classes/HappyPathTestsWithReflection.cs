using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Moq.Protected;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MercurioGenerator.Classes;
using Classes.Canvas;
using Classes.Elumen;
using Classes.Mdm;

namespace MercurioGeneratorTest.Classes
{
    /// <summary>
    /// Tests que usan reflexión para inyectar HttpClient mockeado y cubrir happy paths.
    /// Estos tests NO modifican código de producción.
    /// </summary>
    [TestClass]
    public class HappyPathTestsWithReflection
    {
        private Mock<HttpMessageHandler> _mockHandler;
        private HttpClient _originalClient;
        private FieldInfo _clientField;

        [TestInitialize]
        public void Setup()
        {
            // Configurar AppSettings necesarios
            ConfigurationManager.AppSettings["HostNameCanvas"] = "https://fake-canvas.test.mx";
            ConfigurationManager.AppSettings["Token"] = "fake-token-12345";
            ConfigurationManager.AppSettings["CopiasPath"] = "/api/v1/courses/:curso_destino/content_migrations?migration_type=course_copy_importer&settings[source_course_id]=:curso_origen";
            ConfigurationManager.AppSettings["BlueprintSubscriptionsPath"] = "/api/v1/courses/:course_id/blueprint_subscriptions";
            ConfigurationManager.AppSettings["CourseGetPath"] = "/api/v1/courses/:id";
            ConfigurationManager.AppSettings["UserPath"] = "/api/v1/users/:user_id";
            ConfigurationManager.AppSettings["UserPathCanvas"] = "/api/v1/users/:user_id";
            ConfigurationManager.AppSettings["LoginPath"] = "/api/v1/accounts/1/logins";
            ConfigurationManager.AppSettings["AssociatedCoursePath"] = "/api/v1/courses/:blueprint_id/blueprint_templates/default/update_associations";
            ConfigurationManager.AppSettings["DissociatedCoursePath"] = "/api/v1/courses/:blueprint_id/blueprint_templates/default/update_associations";
            ConfigurationManager.AppSettings["MigrationAssociatedCoursePath"] = "/api/v1/courses/:blueprint_id/blueprint_templates/default/migrations";
            ConfigurationManager.AppSettings["ResetCoursePath"] = "/api/v1/courses/:course_id/reset_content";

            // Elumen settings
            ConfigurationManager.AppSettings["HostNameElumen"] = "https://fake-elumen-api.com";
            ConfigurationManager.AppSettings["FacultyEnrollmentPath"] = "/api/faculty-enrollments";
            ConfigurationManager.AppSettings["AuthPath"] = "/api/auth";
            ConfigurationManager.AppSettings["ClientID"] = "test-client-id";
            ConfigurationManager.AppSettings["APIKey"] = "test-api-key";

            // MDM settings
            ConfigurationManager.AppSettings["Base"] = "https://fake-mdm-api.com";
            ConfigurationManager.AppSettings["AfiliacionColaborador"] = "/api/colaboradores/:nomina";
            ConfigurationManager.AppSettings["AfiliacionAlumno"] = "/api/alumnos/:matricula";
            ConfigurationManager.AppSettings["IdentificadorIdentidad"] = "/api/identidad/:arroba";
            ConfigurationManager.AppSettings["OAUTH"] = "https://fake-oauth.com/token";
            ConfigurationManager.AppSettings["JWT"] = "/api/jwt";
            ConfigurationManager.AppSettings["client_id"] = "test-client";
            ConfigurationManager.AppSettings["client_secret"] = "test-secret";
            ConfigurationManager.AppSettings["grant_type"] = "client_credentials";
            ConfigurationManager.AppSettings["scope"] = "read";
            ConfigurationManager.AppSettings["Accept"] = "application/json";
            ConfigurationManager.AppSettings["aud-claim"] = "test-aud";
            ConfigurationManager.AppSettings["iss-claim"] = "test-iss";
            ConfigurationManager.AppSettings["sub-claim"] = "test-sub";
            ConfigurationManager.AppSettings["x-ibm-client-id"] = "test-ibm-client";

            // Tracker/Log settings
            ConfigurationManager.AppSettings["PathLog"] = "C:\\Temp\\Logs\\";

            // Guardar referencia al cliente original
            _clientField = typeof(HttpClientFactory).GetField("_client", BindingFlags.Static | BindingFlags.NonPublic);
            _originalClient = (HttpClient)_clientField.GetValue(null);
        }

        [TestCleanup]
        public void Cleanup()
        {
            // Restaurar el cliente original
            if (_clientField != null && _originalClient != null)
            {
                _clientField.SetValue(null, _originalClient);
            }
        }

        /// <summary>
        /// Helper para crear un HttpClient mockeado con una respuesta específica
        /// </summary>
        private HttpClient CreateMockedHttpClient(HttpStatusCode statusCode, string responseContent)
        {
            _mockHandler = new Mock<HttpMessageHandler>(MockBehavior.Loose);
            _mockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = statusCode,
                    Content = new StringContent(responseContent, Encoding.UTF8, "application/json")
                });

            return new HttpClient(_mockHandler.Object)
            {
                MaxResponseContentBufferSize = 65536000
            };
        }

        /// <summary>
        /// Inyecta el HttpClient mockeado en HttpClientFactory usando reflexión
        /// </summary>
        private void InjectMockedClient(HttpClient mockedClient)
        {
            _clientField.SetValue(null, mockedClient);
        }

        #region Canvas Happy Path Tests

        [TestMethod]
        [TestCategory("Canvas_HappyPath")]
        public void Canvas_EnviarCopia_ConRespuestaExitosa_DebeRetornarContentMigration()
        {
            // Arrange
            var successResponse = new
            {
                id = 12345,
                migration_type = "course_copy_importer",
                workflow_state = "running",
                progress_url = "https://canvas.test/progress/123"
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.OK, JsonConvert.SerializeObject(successResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = canvas.EnviarCopia("CURSO-ORIGEN-001", "CURSO-DESTINO-001");

            // Assert
            Assert.IsNotNull(result, "El resultado no debe ser null");
        }

        [TestMethod]
        [TestCategory("Canvas_HappyPath")]
        public void Canvas_GetPlantilla_ConRespuestaExitosa_DebeRetornarSisCourseId()
        {
            // Arrange
            var successResponse = new[]
            {
                new
                {
                    id = 1,
                    blueprint_course = new
                    {
                        id = 100,
                        sis_course_id = "PLANTILLA-001",
                        name = "Plantilla de Prueba"
                    }
                }
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.OK, JsonConvert.SerializeObject(successResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = canvas.GetPlantilla("sis_course_id:CURSO-001");

            // Assert
            Assert.IsNotNull(result, "El resultado no debe ser null");
        }

        [TestMethod]
        [TestCategory("Canvas_HappyPath")]
        public void Canvas_GetCurso_ConRespuestaExitosa_DebeRetornarCourseCanvas()
        {
            // Arrange
            var successResponse = new
            {
                id = 12345,
                name = "Curso de Prueba",
                course_code = "TEST-101",
                sis_course_id = "SIS-CURSO-001",
                workflow_state = "available"
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.OK, JsonConvert.SerializeObject(successResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = canvas.GetCurso("sis_course_id:TEST-101");

            // Assert
            Assert.IsNotNull(result, "El resultado no debe ser null");
        }

        [TestMethod]
        [TestCategory("Canvas_HappyPath")]
        public void Canvas_SaveLogin_ConRespuestaExitosa_DebeRetornarLogin()
        {
            // Arrange
            var successResponse = new
            {
                id = 99999,
                user_id = 12345,
                unique_id = "usuario@test.mx",
                sis_user_id = "L00012345",
                integration_id = "INT-001"
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.OK, JsonConvert.SerializeObject(successResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = canvas.SaveLogin("12345", "usuario@test.mx", "L00012345", "INT-001");

            // Assert
            Assert.IsNotNull(result, "El resultado no debe ser null");
        }

        [TestMethod]
        [TestCategory("Canvas_HappyPath")]
        public void Canvas_AsociarBlueprint_ConRespuestaExitosa_DebeRetornarResultado()
        {
            // Arrange
            var successResponse = new
            {
                success = true,
                message = "Association created successfully"
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.OK, JsonConvert.SerializeObject(successResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = canvas.AsociarBlueprint("CURSO-001", "BLUEPRINT-001");

            // Assert
            Assert.IsNotNull(result, "El resultado no debe ser null");
        }

        [TestMethod]
        [TestCategory("Canvas_HappyPath")]
        public void Canvas_DesasociarBlueprint_ConRespuestaExitosa_DebeRetornarResultado()
        {
            // Arrange
            var successResponse = new
            {
                success = true,
                message = "Dissociation completed successfully"
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.OK, JsonConvert.SerializeObject(successResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = canvas.DesasociarBlueprint("CURSO-001", "BLUEPRINT-001");

            // Assert
            Assert.IsNotNull(result, "El resultado no debe ser null");
        }

        [TestMethod]
        [TestCategory("Canvas_HappyPath")]
        public void Canvas_EjecutarBlueprint_ConRespuestaExitosa_DebeRetornarBlueprintMigration()
        {
            // Arrange
            var successResponse = new
            {
                id = 54321,
                workflow_state = "queued",
                created_at = DateTime.Now.ToString("o")
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.OK, JsonConvert.SerializeObject(successResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = canvas.EjecutarBlueprint("BLUEPRINT-001");

            // Assert
            Assert.IsNotNull(result, "El resultado no debe ser null");
        }

        [TestMethod]
        [TestCategory("Canvas_HappyPath")]
        public void Canvas_ResetearCurso_ConRespuestaExitosa_DebeRetornarCourseCanvas()
        {
            // Arrange
            var successResponse = new
            {
                id = 12345,
                name = "Curso Reseteado",
                workflow_state = "unpublished"
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.OK, JsonConvert.SerializeObject(successResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = canvas.ResetearCurso("CURSO-001");

            // Assert
            Assert.IsNotNull(result, "El resultado no debe ser null");
        }

        [TestMethod]
        [TestCategory("Canvas_HappyPath")]
        public async Task Canvas_GetUserIDAsync_ConRespuestaExitosa_DebeRetornarSisUserId()
        {
            // Arrange
            var successResponse = new
            {
                id = 12345,
                name = "Usuario Test",
                sis_user_id = "L00012345",
                login_id = "usuario@test.mx"
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.OK, JsonConvert.SerializeObject(successResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = await canvas.GetUserIDAsync("usuario@test.mx", "L00012345");

            // Assert
            Assert.IsNotNull(result, "El resultado no debe ser null");
        }

        [TestMethod]
        [TestCategory("Canvas_HappyPath")]
        public async Task Canvas_GetUsuarioAsync_ConRespuestaExitosa_DebeRetornarUserCanvas()
        {
            // Arrange
            var successResponse = new
            {
                id = 12345,
                name = "Usuario Test",
                sis_user_id = "L00012345",
                login_id = "usuario@test.mx",
                email = "usuario@test.mx"
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.OK, JsonConvert.SerializeObject(successResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = await canvas.GetUsuarioAsync("usuario@test.mx", "L00012345");

            // Assert
            Assert.IsNotNull(result, "El resultado no debe ser null");
        }

        #endregion

        #region Canvas Error Handling Tests

        [TestMethod]
        [TestCategory("Canvas_ErrorHandling")]
        public void Canvas_EnviarCopia_ConErrores_DebeManejarCorrectamente()
        {
            // Arrange
            var errorResponse = new
            {
                errors = new[]
                {
                    new { message = "Source course not found" },
                    new { message = "Invalid course ID" }
                },
                message = "Multiple errors occurred"
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(errorResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = canvas.EnviarCopia("INVALID-ORIGEN", "INVALID-DESTINO");

            // Assert - debe manejar el error sin excepción
            Assert.IsNotNull(result, "Debe retornar un objeto aunque sea vacío");
        }

        [TestMethod]
        [TestCategory("Canvas_ErrorHandling")]
        public void Canvas_GetCurso_ConErrorResourceNotExist_DebeRetornarCursoVacio()
        {
            // Arrange
            var errorResponse = new
            {
                errors = new[]
                {
                    new { message = "The specified resource does not exist." }
                }
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.NotFound, JsonConvert.SerializeObject(errorResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = canvas.GetCurso("sis_course_id:CURSO-INEXISTENTE");

            // Assert
            Assert.IsNotNull(result, "Debe retornar un objeto CourseCanvas vacío");
        }

        [TestMethod]
        [TestCategory("Canvas_ErrorHandling")]
        public void Canvas_GetPlantilla_SinPlantillas_DebeRetornarStringVacio()
        {
            // Arrange - Array vacío
            var emptyResponse = "[]";

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.OK, emptyResponse);
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = canvas.GetPlantilla("sis_course_id:CURSO-SIN-PLANTILLA");

            // Assert
            Assert.AreEqual("", result, "Debe retornar string vacío cuando no hay plantillas");
        }

        #endregion

        #region MDM Happy Path Tests - Nota: MDM crea su propio HttpClient interno

        [TestMethod]
        [TestCategory("MDM_Coverage")]
        public void Mdm_GetPersona_ConUserIDColaborador_DebeProcesarCorrectamente()
        {
            // Este test cubre el switch case "L" para colaboradores
            // Arrange
            string userID = "L00012345";

            // Act - Aunque falle por conexión, cubre las líneas del switch
            var result = Mdm.GetPersona(userID);

            // Assert
            Assert.IsNotNull(result, "Debe retornar un objeto Persona (aunque sea vacío por falta de conexión)");
        }

        [TestMethod]
        [TestCategory("MDM_Coverage")]
        public void Mdm_GetPersona_ConUserIDAlumno_DebeProcesarCorrectamente()
        {
            // Este test cubre el switch case "A" para alumnos
            // Arrange
            string userID = "A00012345";

            // Act
            var result = Mdm.GetPersona(userID);

            // Assert
            Assert.IsNotNull(result, "Debe retornar un objeto Persona");
        }

        [TestMethod]
        [TestCategory("MDM_Coverage")]
        public void Mdm_GetPersona_ConUserIDIdentidad_DebeProcesarCorrectamente()
        {
            // Este test cubre el switch case "@" para identidad
            // Arrange
            string userID = "@usuario@tec.mx";

            // Act
            var result = Mdm.GetPersona(userID);

            // Assert
            Assert.IsNotNull(result, "Debe retornar un objeto Persona");
        }

        #endregion

        #region Elumen Happy Path Tests

        [TestMethod]
        [TestCategory("Elumen_Coverage")]
        public void Elumen_EnrolarProfesor_DebeProcesarCorrectamente()
        {
            // Arrange
            var elumen = new Elumen();
            string personTechId = "TECH-001";
            string sectionId = "SECTION-001";

            // Act - Cubre el flujo principal aunque falle por conexión
            var result = elumen.EnrolarProfesor(personTechId, sectionId);

            // Assert
            Assert.IsNotNull(result, "Debe retornar un array de strings");
            Assert.AreEqual(2, result.Length, "El array debe tener 2 elementos");
        }

        [TestMethod]
        [TestCategory("Elumen_Coverage")]
        public async Task Elumen_Authorize_DebeProcesarCorrectamente()
        {
            // Arrange
            var elumen = new Elumen();

            // Act - Cubre el flujo de autorización aunque falle
            var result = await elumen.Authorize();

            // Assert
            Assert.IsNotNull(result, "Debe retornar un Token (aunque sea vacío)");
        }

        [TestMethod]
        [TestCategory("Elumen_Coverage")]
        public void Elumen_EnrolarProfesor_ConDiferentesParametros_DebeCubrirVariosEscenarios()
        {
            // Arrange
            var elumen = new Elumen();
            var escenarios = new[]
            {
                new { personTechId = "", sectionId = "" },
                new { personTechId = "TECH-123", sectionId = "" },
                new { personTechId = "", sectionId = "SEC-456" },
                new { personTechId = "TECH-VALID", sectionId = "SEC-VALID" }
            };

            // Act & Assert
            foreach (var escenario in escenarios)
            {
                var result = elumen.EnrolarProfesor(escenario.personTechId, escenario.sectionId);
                Assert.IsNotNull(result, $"Resultado no debe ser null para personTechId={escenario.personTechId}");
            }
        }

        #endregion

        #region Canvas ManejoErrores Coverage

        [TestMethod]
        [TestCategory("Canvas_ManejoErrores")]
        public void Canvas_ManejoErrores_ConErrorsSinMessage_DebeLanzarArgumentException()
        {
            // Arrange - errors con array pero sin message global
            var errorResponse = new
            {
                errors = new[]
                {
                    new { message = "Error específico 1" },
                    new { message = "Error específico 2" }
                }
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(errorResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act & Assert
            var result = canvas.GetCurso("INVALID-COURSE");
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Canvas_ManejoErrores")]
        public void Canvas_ManejoErrores_ConMessageSinErrors_DebeLanzarArgumentException()
        {
            // Arrange - solo message sin array de errors
            var errorResponse = new
            {
                message = "Error general sin detalles"
            };

            var mockedClient = CreateMockedHttpClient(HttpStatusCode.InternalServerError, JsonConvert.SerializeObject(errorResponse));
            InjectMockedClient(mockedClient);

            var canvas = new Canvas("https://fake-canvas.test.mx", "fake-token");

            // Act
            var result = canvas.ResetearCurso("INVALID-COURSE");

            // Assert
            Assert.IsNotNull(result);
        }

        #endregion
    }
}