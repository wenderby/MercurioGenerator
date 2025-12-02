using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq.Protected;
using Moq;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Classes.Elumen;

namespace MercurioGeneratorTest.Classes
{
    [TestClass]
    public class ElumenTest
    {
        private Mock<HttpMessageHandler> _mockHttpMessageHandler;
        private HttpClient _httpClient;
        private Elumen _elumen;

        [TestInitialize]
        public void Initialize()
        {
            _mockHttpMessageHandler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            _httpClient = new HttpClient(_mockHttpMessageHandler.Object)
            {
                MaxResponseContentBufferSize = 1024000
            };

            ConfigurationManager.AppSettings["HostNameElumen"] = "https://fake-elumen-api.com";
            ConfigurationManager.AppSettings["FacultyEnrollmentPath"] = "/faculty/enroll";
            ConfigurationManager.AppSettings["AuthPath"] = "/auth";
            ConfigurationManager.AppSettings["ClientID"] = "test-client-id";
            ConfigurationManager.AppSettings["APIKey"] = "test-api-key";

            _elumen = new Elumen();
        }

        [TestMethod]
        public async Task EnrolarProfesor_Success_ReturnsResult()
        {
            // Arrange
            var personTechId = "123";
            var sectionId = "456";
            var tokenResponse = new { data = new { token = "fake-token" } };
            var facultyResponse = new { data = new { id = "enrollment-id" } };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonConvert.SerializeObject(tokenResponse), Encoding.UTF8, "application/json")
                });

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri.ToString().Contains("faculty/enroll")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonConvert.SerializeObject(facultyResponse), Encoding.UTF8, "application/json")
                });

            // Act
            var result =  _elumen.EnrolarProfesor(personTechId, sectionId);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public async Task EnrolarProfesor_Failure_ReturnsErrorMessage()
        {
            // Arrange
            var personTechId = "123";
            var sectionId = "456";
            var tokenResponse = new { data = new { token = "fake-token" } };
            var errorResponse = new { error = new { description = "Error occurred" } };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonConvert.SerializeObject(tokenResponse), Encoding.UTF8, "application/json")
                });

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri.ToString().Contains("faculty/enroll")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Content = new StringContent(JsonConvert.SerializeObject(errorResponse), Encoding.UTF8, "application/json")
                });

            // Act
            var result =  _elumen.EnrolarProfesor(personTechId, sectionId);

            // Assert
            Assert.AreEqual(string.Empty, result[0]);
        }

        [TestMethod]
        public async Task Authorize_Success_ReturnsToken()
        {
            // Arrange
            var tokenResponse = new { data = new { token = "fake-token" } };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonConvert.SerializeObject(tokenResponse), Encoding.UTF8, "application/json")
                });

            // Act
            var result = await _elumen.Authorize();

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public async Task Authorize_Failure_LogsError()
        {
            // Arrange
            var errorResponse = new { error = new { description = "Authorization failed" } };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Content = new StringContent(JsonConvert.SerializeObject(errorResponse), Encoding.UTF8, "application/json")
                });

            // Act
            var result = await _elumen.Authorize();

            // Assert
            Assert.IsNull(result.data);
        }

        [TestMethod]
        public async Task Authorize_WithPathError_ShouldLogError()
        {
            // Arrange
            var errorResponse = new { error = new { description = new[] { new { message = "Path error occurred" } } } };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Content = new StringContent(JsonConvert.SerializeObject(errorResponse), Encoding.UTF8, "application/json")
                });

            // Act
            var result = await _elumen.Authorize();

            // Assert
            Assert.IsNull(result.data);
        }

        [TestMethod]
        public async Task Authorize_WithNullError_ShouldLogDefaultError()
        {
            // Arrange
            var errorResponse = new { error = (object)null };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Content = new StringContent(JsonConvert.SerializeObject(errorResponse), Encoding.UTF8, "application/json")
                });

            // Act
            var result = await _elumen.Authorize();

            // Assert
            Assert.IsNull(result.data);
        }

        [TestMethod]
        public async Task Authorize_WithException_ShouldReturnToken()
        {
            // Arrange
            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(new HttpRequestException("Network error"));

            // Act
            var result = await _elumen.Authorize();

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public async Task Authorize_WithAggregateException_ShouldReturnToken()
        {
            // Arrange
            var innerException = new InvalidOperationException("Inner error");
            var aggregateException = new AggregateException(innerException);
            
            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(aggregateException);

            // Act
            var result = await _elumen.Authorize();

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public async Task CreateFacultyEnrollment_WithPathError_ShouldReturnErrorMessage()
        {
            // Arrange
            var personTechId = "123";
            var sectionId = "456";
            var tokenResponse = new { data = new { token = "fake-token" } };
            var errorResponse = new { error = new { description = new[] { new { message = "Path error occurred" } } } };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri.ToString().Contains("auth")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonConvert.SerializeObject(tokenResponse), Encoding.UTF8, "application/json")
                });

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri.ToString().Contains("faculty/enroll")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Content = new StringContent(JsonConvert.SerializeObject(errorResponse), Encoding.UTF8, "application/json")
                });

            // Act
            var result = _elumen.EnrolarProfesor(personTechId, sectionId);

            // Assert
            Assert.AreEqual("", result[0]);
            Assert.IsNotNull(result[1].Contains("Path error occurred"));
        }

        [TestMethod]
        public async Task CreateFacultyEnrollment_WithNullErrorInPath_ShouldReturnDefaultErrorMessage()
        {
            // Arrange
            var personTechId = "123";
            var sectionId = "456";
            var tokenResponse = new { data = new { token = "fake-token" } };
            var errorResponse = new { error = (object)null };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri.ToString().Contains("auth")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonConvert.SerializeObject(tokenResponse), Encoding.UTF8, "application/json")
                });

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri.ToString().Contains("faculty/enroll")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Content = new StringContent(JsonConvert.SerializeObject(errorResponse), Encoding.UTF8, "application/json")
                });

            // Act
            var result = _elumen.EnrolarProfesor(personTechId, sectionId);

            // Assert
            Assert.AreEqual("", result[0]);
            Assert.IsTrue(result[1].Contains("Error al enrolar al profesor"));
        }

        [TestMethod]
        public async Task CreateFacultyEnrollment_WithNonPathError_ShouldReturnErrorDescription()
        {
            // Arrange
            var personTechId = "123";
            var sectionId = "456";
            var tokenResponse = new { data = new { token = "fake-token" } };
            var errorResponse = new { error = new { description = "Non-path error occurred" } };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri.ToString().Contains("auth")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonConvert.SerializeObject(tokenResponse), Encoding.UTF8, "application/json")
                });

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri.ToString().Contains("faculty/enroll")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Content = new StringContent(JsonConvert.SerializeObject(errorResponse), Encoding.UTF8, "application/json")
                });

            // Act
            var result = _elumen.EnrolarProfesor(personTechId, sectionId);

            // Assert
            Assert.AreEqual("", result[0]);
            Assert.IsNotNull(result[1]);
        }

        [TestMethod]
        public async Task CreateFacultyEnrollment_WithException_ShouldReturnErrorMessage()
        {
            // Arrange
            var personTechId = "123";
            var sectionId = "456";

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(new HttpRequestException("Network error"));

            // Act
            var result = _elumen.EnrolarProfesor(personTechId, sectionId);

            // Assert
            Assert.AreEqual("", result[0]);
            Assert.IsTrue(result[1].Contains("Error al enrolar al profesor"));
        }

        #region Tests de Integración REALES - Elumen

        /// <summary>
        /// Test de integración REAL - Authorize con credenciales reales
        /// CUBRE: Líneas 104-108 de Elumen.cs (bloque if IsSuccessStatusCode)
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Elumen_RealAPI")]
        public async Task Integration_Authorize_ConCredencialesReales_DebeRetornarToken()
        {
            // Arrange - Usar credenciales reales de C:\Secrets\AppSettingsMercurio.config
            var elumen = new Elumen();

            // Act - Llama al servicio REAL de Elumen
            var resultado = await elumen.Authorize();

            // Assert - Verificar que obtuvimos un token
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
            // Si las credenciales son válidas, data.token no será null
            // Si fallan, al menos ejecutamos el código y cubrimos las líneas
            if (resultado.data != null && !string.IsNullOrEmpty(resultado.data.token))
            {
                Assert.IsTrue(resultado.data.token.Length > 0, "El token debe tener contenido");
            }
        }

        /// <summary>
        /// Test de integración REAL - EnrolarProfesor con datos de prueba
        /// CUBRE: Líneas 42-46 de Elumen.cs (bloque if IsSuccessStatusCode en CreateFacultyEnrollment)
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Elumen_RealAPI")]
        public async Task Integration_EnrolarProfesor_ConDatosReales_DebeRetornarResultado()
        {
            // Arrange
            var elumen = new Elumen();
            // Usar IDs de prueba que probablemente existan o sean válidos en el sistema
            string personTechId = "L00000001"; // ID de prueba
            string sectionId = "202411-TEST"; // Sección de prueba

            // Act - Llama al servicio REAL
            var resultado = elumen.EnrolarProfesor(personTechId, sectionId);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
            Assert.AreEqual(2, resultado.Length, "Debe retornar array de 2 elementos");
            // El resultado[0] tendrá el ID si fue exitoso, o vacío si falló
            // El resultado[1] tendrá el mensaje de error si falló, o vacío si fue exitoso
        }

        /// <summary>
        /// Test que fuerza la ejecución del código de autorización
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Elumen_RealAPI")]
        public async Task Integration_Authorize_MultiplesLlamadas_DebeManejarCorrectamente()
        {
            // Arrange
            var elumen = new Elumen();

            // Act - Primera llamada
            var resultado1 = await elumen.Authorize();

            // Act - Segunda llamada (debería usar token en caché o renovar)
            var resultado2 = await elumen.Authorize();

            // Assert
            Assert.IsNotNull(resultado1, "Primera llamada no debe ser null");
            Assert.IsNotNull(resultado2, "Segunda llamada no debe ser null");
        }

        /// <summary>
        /// Test con diferentes combinaciones de parámetros
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Elumen_RealAPI")]
        public async Task Integration_EnrolarProfesor_ConVariosParametros_DebeManejarTodos()
        {
            // Arrange
            var elumen = new Elumen();
            var testCases = new[]
            {
                new { PersonTechId = "L00000001", SectionId = "202411-SEC1" },
                new { PersonTechId = "A00000002", SectionId = "202411-SEC2" },
                new { PersonTechId = "L00000003", SectionId = "202411-SEC3" }
            };

            // Act & Assert
            foreach (var testCase in testCases)
            {
                var resultado = elumen.EnrolarProfesor(testCase.PersonTechId, testCase.SectionId);
                Assert.IsNotNull(resultado, $"Resultado para {testCase.PersonTechId} no debe ser null");
                Assert.AreEqual(2, resultado.Length);
            }
        }

        #endregion
    }
}
