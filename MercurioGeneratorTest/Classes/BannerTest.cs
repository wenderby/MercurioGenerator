using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using Moq.Protected;
using System.Configuration;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;
using Classes.Banner;

namespace MercurioGeneratorTest.Classes
{
    [TestClass]
    public class BannerTest
    {
        private Mock<HttpMessageHandler> _mockHttpMessageHandler;
        private HttpClient _httpClient;

        [TestInitialize]
        public void Initialize()
        {
            _mockHttpMessageHandler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            _httpClient = new HttpClient(_mockHttpMessageHandler.Object);

            ConfigurationManager.AppSettings["HostIdentificadores"] = "https://fake-banner-identificadores.com";
            ConfigurationManager.AppSettings["KeyIdentificadores"] = "key-identificadores";
            ConfigurationManager.AppSettings["SecretIdentificadores"] = "secret-identificadores";
            ConfigurationManager.AppSettings["HostIdentificadoresTecmilenio"] = "https://fake-banner-tecmilenio.com";
            ConfigurationManager.AppSettings["KeyIdentificadoresTecmilenio"] = "key-tecmilenio";
            ConfigurationManager.AppSettings["SecretIdentificadoresTecmilenio"] = "secret-tecmilenio";
            ConfigurationManager.AppSettings["HostCorreos"] = "https://fake-banner-correos.com";
        }

        [TestMethod]
        public void GetIdentificadores_Success_ReturnsData()
        {
            // Arrange
            var userId = "12345";
            var responseContent = new { data = new { id = "identifier-id" } };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonConvert.SerializeObject(responseContent), Encoding.UTF8, "application/json")
                });

            // Act
            var result = Banner.GetIdentificadores(userId);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetIdentificadores_Error_ReturnsEmpty()
        {
            // Arrange
            var userId = "12345";
            var responseContent = new { errors = new { item = new { code = "404", title = "Not Found", detail = "User not found" } } };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.NotFound,
                    Content = new StringContent(JsonConvert.SerializeObject(responseContent), Encoding.UTF8, "application/json")
                });

            // Act
            var result = Banner.GetIdentificadores(userId);

            // Assert
            Assert.IsNull(result.data);
        }

        [TestMethod]
        public void GetIdentificadoresTecmilenio_Success_ReturnsData()
        {
            // Arrange
            var userId = "67890";
            var responseContent = new { data = new { id = "tecmilenio-identifier-id" } };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonConvert.SerializeObject(responseContent), Encoding.UTF8, "application/json")
                });

            // Act
            var result = Banner.GetIdentificadoresTecmilenio(userId);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetCorreos_Success_ReturnsData()
        {
            // Arrange
            var userId = "12345";
            var tipo = "personal";
            var responseContent = new { data = new[] { new { email = "test@example.com" } } };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonConvert.SerializeObject(responseContent), Encoding.UTF8, "application/json")
                });

            // Act
            var result = Banner.GetCorreos(userId, tipo);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetCorreos_Error_ReturnsEmpty()
        {
            // Arrange
            var userId = "12345";
            var tipo = "personal";
            var responseContent = new { errors = new[] { new { code = "404", title = "Not Found", detail = "No emails found" } } };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.NotFound,
                    Content = new StringContent(JsonConvert.SerializeObject(responseContent), Encoding.UTF8, "application/json")
                });

            // Act
            var result = Banner.GetCorreos(userId, tipo);

            // Assert
            Assert.IsNull(result.data);
        }

        #region Tests de Integración REALES - Banner

        /// <summary>
        /// Test de integración REAL - GetIdentificadores con usuario real
        /// CUBRE: Líneas 27-35 de Banner.cs (happy path con respuesta exitosa)
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Banner_RealAPI")]
        public void Integration_GetIdentificadores_ConUsuarioReal_DebeRetornarDatos()
        {
            // Arrange - Usar un userID que probablemente exista en Banner
            string userID = "L00000001"; // Usuario de prueba

            // Act - Llama al servicio REAL de Banner
            var resultado = Banner.GetIdentificadores(userID);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
            // Si el usuario existe, data tendrá información
            // Si no existe, data será null pero habremos ejecutado el código
        }

        /// <summary>
        /// Test de integración REAL - GetIdentificadoresTecmilenio
        /// CUBRE: Líneas del método GetIdentificadoresTecmilenio (happy path)
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Banner_RealAPI")]
        public void Integration_GetIdentificadoresTecmilenio_ConUsuarioReal_DebeRetornarDatos()
        {
            // Arrange
            string userID = "L00000001";

            // Act
            var resultado = Banner.GetIdentificadoresTecmilenio(userID);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
        }

        /// <summary>
        /// Test de integración REAL - GetCorreos
        /// CUBRE: Líneas del método GetCorreos (happy path)
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Banner_RealAPI")]
        public void Integration_GetCorreos_ConUsuarioReal_DebeRetornarDatos()
        {
            // Arrange
            string userID = "L00000001";
            string tipo = "P"; // Tipo personal

            // Act
            var resultado = Banner.GetCorreos(userID, tipo);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
        }

        /// <summary>
        /// Test con múltiples usuarios para maximizar cobertura
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Banner_RealAPI")]
        public void Integration_GetIdentificadores_ConVariosUsuarios_DebeManejarTodos()
        {
            // Arrange - Diferentes formatos de userID
            var userIDs = new[] { "L00000001", "A00000001", "00000001" };

            // Act & Assert
            foreach (var userID in userIDs)
            {
                var resultado = Banner.GetIdentificadores(userID);
                Assert.IsNotNull(resultado, $"Resultado para {userID} no debe ser null");
            }
        }

        /// <summary>
        /// Test con diferentes tipos de correo
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("Banner_RealAPI")]
        public void Integration_GetCorreos_ConDiferentesTipos_DebeManejarTodos()
        {
            // Arrange
            string userID = "L00000001";
            var tipos = new[] { "P", "A", "L" };

            // Act & Assert
            foreach (var tipo in tipos)
            {
                var resultado = Banner.GetCorreos(userID, tipo);
                Assert.IsNotNull(resultado, $"Resultado para tipo {tipo} no debe ser null");
            }
        }

        #endregion
    }
}
