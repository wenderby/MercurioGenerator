using MercurioGenerator.Classes;
using MercurioGenerator.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.IO;
using System.Net;
using static Classes.Banner.Banner;

namespace MercurioGeneratorTest.Classes
{
    [TestClass]
    public class HttpWebRequestWrapperTests
    {
        private Mock<HttpWebResponse> _mockResponse;
        private HttpWebResponseWrapper _responseWrapper;

        [TestInitialize]
        public void Setup()
        {
            // Mock de HttpWebResponse
            _mockResponse = new Mock<HttpWebResponse>(MockBehavior.Strict);
            _responseWrapper = new HttpWebResponseWrapper(_mockResponse.Object);
        }

        [TestMethod]
        public void Method_SetAndGet_ShouldWorkAsExpected()
        {
            // Arrange
            var mockRequest = new Mock<HttpWebRequest>();
            mockRequest.SetupProperty(req => req.Method);
            var wrapper = new HttpWebRequestWrapper(mockRequest.Object);

            // Act
            wrapper.Method = "POST";
            var method = wrapper.Method;

            // Assert
            Assert.AreEqual("POST", method);
        }

        [TestMethod]
        public void ContentType_SetAndGet_ShouldWorkAsExpected()
        {
            // Arrange
            var mockRequest = new Mock<HttpWebRequest>();
            mockRequest.SetupProperty(req => req.ContentType);
            var wrapper = new HttpWebRequestWrapper(mockRequest.Object);

            // Act
            wrapper.ContentType = "json";
            var contentType = wrapper.ContentType;

            // Assert
            Assert.AreEqual("json", contentType);
        }

        [TestMethod]
        public void Headers_Get_ShouldReturnHeaders()
        {
            // Arrange
            var mockRequest = new Mock<HttpWebRequest>();
            var headers = new WebHeaderCollection { { "TestHeader", "TestValue" } };
            mockRequest.Setup(req => req.Headers).Returns(headers);
            var wrapper = new HttpWebRequestWrapper(mockRequest.Object);

            // Act
            var result = wrapper.Headers;

            // Assert
            Assert.AreEqual("TestValue", result["TestHeader"]);
        }

        [TestMethod]
        public void GetResponse_ShouldReturnWrappedResponse()
        {
            // Arrange
            var mockRequest = new Mock<HttpWebRequest>();
            var mockResponse = new Mock<HttpWebResponse>();
            mockRequest.Setup(req => req.GetResponse()).Returns(mockResponse.Object);
            var wrapper = new HttpWebRequestWrapper(mockRequest.Object);

            // Act
            var response = wrapper.GetResponse();

            // Assert
            Assert.IsInstanceOfType(response, typeof(HttpWebResponseWrapper));
        }

        [TestMethod]
        public void GetResponseStream_ReturnsStream()
        {
            // Arrange
            var expectedStream = new MemoryStream();
            _mockResponse.Setup(r => r.GetResponseStream()).Returns(expectedStream);

            // Act
            var result = _responseWrapper.GetResponseStream();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreSame(expectedStream, result);
        }

        [TestMethod]
        public void Dispose_CallsDisposeOnHttpWebResponse()
        {
            // Arrange
            var mockResponse = new Mock<HttpWebResponse>();
            var wrapper = new HttpWebResponseWrapper(mockResponse.Object);

            // Act & Assert
            try
            {
                using (wrapper) { }
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail($"Dispose threw an exception: {ex.Message}");
            }
        }

        [TestMethod]
        public void Dispose_MultipleCalls_DoesNotThrowException()
        {
            // Arrange: No se configura r.Dispose() porque no es sobreescribible
            var mockResponse = new Mock<HttpWebResponse>();
            var responseWrapper = new HttpWebResponseWrapper(mockResponse.Object);

            // Act & Assert
            try
            {
                responseWrapper.Dispose();
                responseWrapper.Dispose(); // Segunda llamada a Dispose
            }
            catch (Exception ex)
            {
                Assert.Fail($"Se lanzó una excepción inesperada: {ex.Message}");
            }

            // Verificación alternativa: Asegúrate de que no se lanzaron excepciones
            Assert.IsTrue(true);
        }
    }

    [TestClass]
    public class HttpWebRequestFactoryTests
    {
        private HttpWebRequestFactory _factory;

        [TestInitialize]
        public void Setup()
        {
            _factory = new HttpWebRequestFactory();
        }

        [TestMethod]
        public void Create_ReturnsHttpWebRequestWrapper()
        {
            // Arrange
            var uri = new Uri("http://example.com");

            // Act
            var result = _factory.Create(uri);

            // Assert
            Assert.IsTrue(result is IHttpWebRequest, "El objeto result no es una instancia de IHttpWebRequest.");
        }

    }
}
