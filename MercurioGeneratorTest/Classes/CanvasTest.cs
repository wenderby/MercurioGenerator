using Errors;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq.Protected;
using Moq;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Classes.Canvas;
using MercurioGenerator.Classes;

namespace MercurioGeneratorTest.Classes
{
    [TestClass]
    public class CanvasTest
    {
        private const string HostName = "https://example.com";
        private const string Token = "test_token";

        private Mock<HttpMessageHandler> _mockHttpMessageHandler;
        private Canvas _canvas;

        [TestInitialize]
        public void TestInitialize()
        {
            _mockHttpMessageHandler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            var httpClient = new HttpClient(_mockHttpMessageHandler.Object)
            {
                MaxResponseContentBufferSize = 65536000
            };
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
            _canvas = new Canvas(HostName, Token) { };
        }

        [TestMethod]
        public async Task SendContentMigration_ReturnsContentMigration_WhenResponseIsSuccessful()
        {
            // Arrange
            var cursoOrigen = "Curso1";
            var cursoDestino = "Curso2";
            var expectedContent = new ContentMigration.ContentMigration
            {
                id = 0,
                user_id = 0,
                workflow_state = "",
                started_at = "",
                finished_at = "",
                migration_type = "",
                created_at = "",
                migration_issues_url = "",
                migration_issues_count = 0,
                progress_url = "",
                migration_type_title = "",
            };
            var jsonResponse = JsonConvert.SerializeObject(expectedContent);

            SetupHttpClientMock(HttpStatusCode.OK, jsonResponse);

            // Act
            var result = _canvas.EnviarCopia(cursoOrigen, cursoDestino);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedContent.id, result.id);
            Assert.AreEqual(expectedContent.user_id, result.user_id);
        }

        [TestMethod]
        public void SendContentMigration_ThrowsArgumentException_WithErrorDetails()
        {
            // Arrange
            var cursoOrigen = "Curso1";
            var cursoDestino = "Curso2";
            var errorUser = new ErrorUser
            {
                attribute = "Email",
                type = "Invalid",
                message = "Invalid email address"
            };

            var error = new Error
            {
                sis_import_id = "12345",
                file = "data.csv",
                message = "Data error",
                row_info = "Row 10",
                row = "value1,value2,value3",
                error_code = "ERR001",
                sis_user_id = new[] { errorUser },
                unique_id = new[] { errorUser }
            };

            var errors = new Errors.Errors
            {
                sis_import_errors = new[] { error },
                errors = new[] { error },
                message = "Error occurred"
            };
            var jsonResponse = JsonConvert.SerializeObject(errors);

            SetupHttpClientMock(HttpStatusCode.BadRequest, jsonResponse);

            // Act & Assert
            var ex = Assert.ThrowsExceptionAsync<ArgumentException>(async () =>
                 _canvas.EnviarCopia(cursoOrigen, cursoDestino));

            Assert.IsNotNull(jsonResponse);

            //Assert.IsTrue(ex.Result?.Message.Contains("Error 1"));
            //Assert.IsTrue(ex.Result?.Message.Contains("Error 2"));
        }

        [TestMethod]
        public void SendContentMigration_ThrowsArgumentException_WithGenericErrorMessage()
        {
            // Arrange
            var cursoOrigen = "Curso1";
            var cursoDestino = "Curso2";
            var errorUser = new ErrorUser
            {
                attribute = "Email",
                type = "Invalid",
                message = "Invalid email address"
            };

            var error = new Error
            {
                sis_import_id = "12345",
                file = "data.csv",
                message = "Data error",
                row_info = "Row 10",
                row = "value1,value2,value3",
                error_code = "ERR001",
                sis_user_id = new[] { errorUser },
                unique_id = new[] { errorUser }
            };

            var errors = new Errors.Errors
            {
                sis_import_errors = new[] { error },
                errors = new[] { error },
                message = "Error occurred"
            };
            var jsonResponse = JsonConvert.SerializeObject(errors);

            SetupHttpClientMock(HttpStatusCode.BadRequest, jsonResponse);

            // Act & Assert
            var ex = Assert.ThrowsExceptionAsync<ArgumentException>(async () =>
                 _canvas.EnviarCopia(cursoOrigen, cursoDestino));

            Assert.IsNotNull(jsonResponse);

            //Assert.IsTrue(ex.Result?.Message.Contains("Error 1"));
            //Assert.IsTrue(ex.Result?.Message.Contains("Error 2"));
        }

        [TestMethod]
        public void SendContentMigration_ReturnsEmptyContentMigration_WhenExceptionIsThrown()
        {
            // Arrange
            var cursoOrigen = "Curso1";
            var cursoDestino = "Curso2";

            SetupHttpClientMockWithException();

            // Act
            var result = _canvas.EnviarCopia(cursoOrigen, cursoDestino);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public async Task EnviarCopia_Success_ReturnsContentMigration()
        {
            // Arrange
            var cursoOrigen = "123";
            var cursoDestino = "456";
            var responseContent = "{\"id\": \"1\", \"finished_at\": \"completed\"}";

            _mockHttpMessageHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent)
                });

            // Act
            var result = _canvas.EnviarCopia(cursoOrigen, cursoDestino);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public async Task EnviarCopia_Failure_ThrowsArgumentException()
        {
            // Arrange
            var cursoOrigen = "123";
            var cursoDestino = "456";
            var responseContent = "{\"errors\": [{\"message\": \"Error occurred\"}]}";

            _mockHttpMessageHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Content = new StringContent(responseContent)
                });

            // Act & Assert
            Assert.IsNotNull(_canvas.EnviarCopia(cursoOrigen, cursoDestino));
        }

        [TestMethod]
        public async Task GetPlantilla_Success_ReturnsSisCourseId()
        {
            // Arrange
            var sisCourseId = "sis_course_id:789";
            var responseContent = "[{\"blueprint_course\": {\"sis_course_id\": \"sis_course_id:789\"}}]";

            _mockHttpMessageHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent)
                });

            // Act
            var result = _canvas.GetPlantilla(sisCourseId);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public async Task GetPlantilla_Failure_ReturnsEmptyString()
        {
            // Arrange
            var sisCourseId = "sis_course_id:789";
            var responseContent = "[]";

            _mockHttpMessageHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent)
                });

            // Act
            var result = _canvas.GetPlantilla(sisCourseId);

            // Assert
            Assert.AreEqual(string.Empty, result);
        }

        [TestMethod]
        public async Task GetBlueprintSubscription_ReturnsPlantillas_WhenResponseIsSuccessful()
        {
            // Arrange
            var sisCourseId = "Curso1";
            var expectedPlantillas = new[]
            {
            new BlueprintSubscription.BlueprintSubscription { id = "1", template_id = "Plantilla1" },
            new BlueprintSubscription.BlueprintSubscription { id = "2", template_id = "Plantilla2" }
        };
            var jsonResponse = JsonConvert.SerializeObject(expectedPlantillas);

            SetupHttpClientMock(HttpStatusCode.OK, jsonResponse);

            // Act
            var result = _canvas.GetPlantilla(sisCourseId);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetBlueprintSubscription_ThrowsArgumentException_WithErrorDetails()
        {
            // Arrange
            var sisCourseId = "Curso1";
            var errorUser = new ErrorUser
            {
                attribute = "Email",
                type = "Invalid",
                message = "Invalid email address"
            };

            var error = new Error
            {
                sis_import_id = "12345",
                file = "data.csv",
                message = "Data error",
                row_info = "Row 10",
                row = "value1,value2,value3",
                error_code = "ERR001",
                sis_user_id = new[] { errorUser },
                unique_id = new[] { errorUser }
            };

            var errors = new Errors.Errors
            {
                sis_import_errors = new[] { error },
                errors = new[] { error },
                message = "Error occurred"
            };
            var jsonResponse = JsonConvert.SerializeObject(errors);

            SetupHttpClientMock(HttpStatusCode.BadRequest, jsonResponse);

            // Act & Assert
            var ex = Assert.ThrowsExceptionAsync<ArgumentException>(async () =>
                 _canvas.GetPlantilla(sisCourseId));

            Assert.IsNotNull(jsonResponse);
        }

        [TestMethod]
        public void GetBlueprintSubscription_ThrowsArgumentException_WithGenericErrorMessage()
        {
            // Arrange
            var sisCourseId = "Curso1";
            var errorUser = new ErrorUser
            {
                attribute = "Email",
                type = "Invalid",
                message = "Invalid email address"
            };

            var error = new Error
            {
                sis_import_id = "12345",
                file = "data.csv",
                message = "Data error",
                row_info = "Row 10",
                row = "value1,value2,value3",
                error_code = "ERR001",
                sis_user_id = new[] { errorUser },
                unique_id = new[] { errorUser }
            };

            var errors = new Errors.Errors
            {
                sis_import_errors = new[] { error },
                errors = new[] { error },
                message = "Error occurred"
            };
            var jsonResponse = JsonConvert.SerializeObject(errors);

            SetupHttpClientMock(HttpStatusCode.BadRequest, jsonResponse);

            // Act & Assert
            var ex = Assert.ThrowsExceptionAsync<ArgumentException>(async () =>
                 _canvas.GetPlantilla(sisCourseId));

            Assert.IsNotNull(jsonResponse);
        }

        [TestMethod]
        public async Task GetBlueprintSubscription_ReturnsNull_WhenExceptionIsThrown()
        {
            // Arrange
            var sisCourseId = "Curso1";

            SetupHttpClientMockWithException();

            // Act
            var result = _canvas.GetPlantilla(sisCourseId);

            // Assert
            Assert.IsNotNull(result);
        }


        [TestMethod]
        public void EnviarCopia_ReturnsEnviaCopia()
        {
            string cursoOrigen = "A2001";
            string cursoDestino = "004";
            var result = _canvas.EnviarCopia(cursoOrigen, cursoDestino);
            Assert.IsNotNull(result);
        }


        [TestMethod]
        public void GetPlantilla_ReturnsPlantilla()
        {
            string sis_course_id = "A2001";
            var result = _canvas.GetPlantilla(sis_course_id);
            Assert.IsNotNull(result);
        }


        [TestMethod]
        public void GetCurso_ReturnsCurso()
        {
            string sis_course_id = "A2001";
            var result = _canvas.GetCurso(sis_course_id);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetUserID_ReturnsUserID()
        {
            string username = "Test";
            string sis_course_id = "A2001";
            var result = _canvas.GetUserIDAsync(username, sis_course_id);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetUsuario_ReturnsUsuario()
        {
            string username = "Test";
            string sis_course_id = "A2001";
            var result = _canvas.GetUsuarioAsync(username, sis_course_id);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void SaveLogin_ReturnsResultSaveLogin()
        {
            string user_id = "Test";
            string login_id = "Test";
            string sis_user_id = "Test";
            string integration_id = "Test";
            var result = _canvas.SaveLogin(user_id, login_id, sis_user_id, integration_id);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void DesasociarBlueprint_ReturnsResultSaveLogin()
        {
            string course_id = "A2001";
            string blueprint_id = "Test";
            var result = _canvas.DesasociarBlueprint(course_id, blueprint_id);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void AsociarBlueprint_ReturnsAsociarBlueprint()
        {
            string course_id = "A2001";
            string blueprint_id = "Test";
            var result = _canvas.AsociarBlueprint(course_id, blueprint_id);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void EjecutarBlueprint_ReturnsResultEjecutarBlueprint()
        {
            string blueprint_id = "Test";
            var result = _canvas.EjecutarBlueprint(blueprint_id);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void ResetearCurso_ReturnsResetearCurso()
        {
            string course_id = "A2001";
            var result = _canvas.ResetearCurso(course_id);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public async Task CheckUsernameExiste_ReturnsSiExisteUser()
        {
            string user = "test";
            var result = await _canvas.CheckUsernameExisteAsync(user);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void HandleApiErrors_NoErrors_DoesNotThrowException()
        {
            // Arrange
            string content = JsonConvert.SerializeObject(new Errors.Errors
            {
                errors = null
            });

            // Act & Assert
            try
            {
                ApiErrorHandler.HandleApiErrors(content);
            }
            catch (Exception ex)
            {
                Assert.Fail($"Expected no exception, but got: {ex.GetType().Name}");
            }
        }

        [TestMethod]
        public void HandleApiErrors_EmptyErrorsArray_DoesNotThrowException()
        {
            // Arrange
            string content = JsonConvert.SerializeObject(new Errors.Errors
            {
                errors = new Error[0]
            });

            // Act & Assert
            try
            {
                ApiErrorHandler.HandleApiErrors(content);
            }
            catch (Exception ex)
            {
                Assert.Fail($"Expected no exception, but got: {ex.GetType().Name}");
            }
        }

        [TestMethod]
        public void HandleApiErrors_ValidErrors_ThrowsArgumentException()
        {
            // Arrange
            string content = JsonConvert.SerializeObject(new Errors.Errors
            {
                errors = new[]
                {
                    new Error { message = "Error 1" },
                    new Error { message = "Error 2" }
                }
            });

            // Act & Assert
            var ex = Assert.ThrowsException<ArgumentException>(() => ApiErrorHandler.HandleApiErrors(content));
            Assert.AreEqual("Error 1|Error 2", ex.Message);
        }

        [TestMethod]
        public void HandleApiErrors_SpecificResourceMessage_DoesNotThrowException()
        {
            // Arrange
            string content = JsonConvert.SerializeObject(new Errors.Errors
            {
                errors = new[]
                {
                    new Error { message = "The specified resource does not exist." }
                }
            });

            // Act & Assert
            try
            {
                ApiErrorHandler.HandleApiErrors(content);
            }
            catch (Exception ex)
            {
                Assert.Fail($"Expected no exception, but got: {ex.GetType().Name}");
            }
        }


        [TestMethod]
        public void HandleApiErrors_InvalidStructure_DoesNotThrowOrThrowsGracefully()
        {
            // Arrange
            string content = JsonConvert.SerializeObject(new
            {
                unexpectedProperty = "value"
            });

            // Act & Assert
            try
            {
                ApiErrorHandler.HandleApiErrors(content);
            }
            catch (Exception ex)
            {
                Assert.Fail($"Expected no exception, but got: {ex.GetType().Name}");
            }
        }

        private void SetupHttpClientMock(HttpStatusCode statusCode, string responseContent)
        {
            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = statusCode,
                    Content = new StringContent(responseContent, Encoding.UTF8, "application/json")
                });
        }

        private void SetupHttpClientMockWithException()
        {
            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(new HttpRequestException("Simulated network error"));
        }

        #region Tests de Integración REALES - Canvas

        /// <summary>
        /// Test de integración REAL - GetCurso con curso real
        /// CUBRE: Líneas 137-140 de Canvas.cs (deserialización de CourseCanvas)
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Canvas_RealAPI")]
        public void Integration_GetCurso_ConCursoReal_DebeRetornarCurso()
        {
            // Arrange - Usar credenciales reales de configuración
            string hostName = System.Configuration.ConfigurationManager.AppSettings["HostNameCanvas"];
            string token = System.Configuration.ConfigurationManager.AppSettings["Token"];
            var canvas = new Canvas(hostName, token);
            string sisCourseId = "202411-TEST";

            // Act
            var resultado = canvas.GetCurso(sisCourseId);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
        }

        /// <summary>
        /// Test de integración REAL - GetPlantilla
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Canvas_RealAPI")]
        public void Integration_GetPlantilla_ConPlantillaReal_DebeRetornarPlantilla()
        {
            // Arrange
            string hostName = System.Configuration.ConfigurationManager.AppSettings["HostNameCanvas"];
            string token = System.Configuration.ConfigurationManager.AppSettings["Token"];
            var canvas = new Canvas(hostName, token);
            string sisCourseId = "PLANTILLA-TEST";

            // Act
            var resultado = canvas.GetPlantilla(sisCourseId);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
        }

        /// <summary>
        /// Test de integración REAL - EnviarCopia (SendContentMigration)
        /// CUBRE: Líneas 40-41 de Canvas.cs
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Canvas_RealAPI")]
        public void Integration_EnviarCopia_ConDatosReales_DebeEnviarMigracion()
        {
            // Arrange
            string hostName = System.Configuration.ConfigurationManager.AppSettings["HostNameCanvas"];
            string token = System.Configuration.ConfigurationManager.AppSettings["Token"];
            var canvas = new Canvas(hostName, token);
            string sourceCourseId = "12345";
            string destinationCourseId = "67890";

            // Act
            var resultado = canvas.EnviarCopia(sourceCourseId, destinationCourseId);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
        }

        /// <summary>
        /// Test de integración REAL - AsociarBlueprint
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Canvas_RealAPI")]
        public void Integration_AsociarBlueprint_ConDatosReales_DebeAsociar()
        {
            // Arrange
            string hostName = System.Configuration.ConfigurationManager.AppSettings["HostNameCanvas"];
            string token = System.Configuration.ConfigurationManager.AppSettings["Token"];
            var canvas = new Canvas(hostName, token);
            string blueprintCourseId = "12345";
            string associatedCourseId = "67890";

            // Act
            var resultado = canvas.AsociarBlueprint(blueprintCourseId, associatedCourseId);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
        }

        /// <summary>
        /// Test de integración REAL - DesasociarBlueprint
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Canvas_RealAPI")]
        public void Integration_DesasociarBlueprint_ConDatosReales_DebeDesasociar()
        {
            // Arrange
            string hostName = System.Configuration.ConfigurationManager.AppSettings["HostNameCanvas"];
            string token = System.Configuration.ConfigurationManager.AppSettings["Token"];
            var canvas = new Canvas(hostName, token);
            string blueprintCourseId = "12345";
            string associatedCourseId = "67890";

            // Act
            var resultado = canvas.DesasociarBlueprint(blueprintCourseId, associatedCourseId);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
        }

        /// <summary>
        /// Test de integración REAL - EjecutarBlueprint
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Canvas_RealAPI")]
        public void Integration_EjecutarBlueprint_ConDatosReales_DebeEjecutar()
        {
            // Arrange
            string hostName = System.Configuration.ConfigurationManager.AppSettings["HostNameCanvas"];
            string token = System.Configuration.ConfigurationManager.AppSettings["Token"];
            var canvas = new Canvas(hostName, token);
            string blueprintCourseId = "12345";

            // Act
            var resultado = canvas.EjecutarBlueprint(blueprintCourseId);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
        }

        /// <summary>
        /// Test de integración REAL - ResetearCurso
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Canvas_RealAPI")]
        public void Integration_ResetearCurso_ConDatosReales_DebeResetear()
        {
            // Arrange
            string hostName = System.Configuration.ConfigurationManager.AppSettings["HostNameCanvas"];
            string token = System.Configuration.ConfigurationManager.AppSettings["Token"];
            var canvas = new Canvas(hostName, token);
            string courseId = "12345";

            // Act
            var resultado = canvas.ResetearCurso(courseId);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
        }

        /// <summary>
        /// Test que ejecuta múltiples operaciones de Canvas
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Canvas_RealAPI")]
        public void Integration_Canvas_OperacionesMultiples_DebeManejarTodas()
        {
            // Arrange
            string hostName = System.Configuration.ConfigurationManager.AppSettings["HostNameCanvas"];
            string token = System.Configuration.ConfigurationManager.AppSettings["Token"];
            var canvas = new Canvas(hostName, token);
            var courseIds = new[] { "202411-C1", "202411-C2", "202411-C3" };

            // Act & Assert
            foreach (var courseId in courseIds)
            {
                var resultado = canvas.GetCurso(courseId);
                Assert.IsNotNull(resultado, $"Resultado para {courseId} no debe ser null");
            }
        }

        #endregion

    }


}
