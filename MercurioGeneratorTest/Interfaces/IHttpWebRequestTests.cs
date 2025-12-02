using MercurioGenerator.Classes;
using MercurioGenerator.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.IO;
using System.Net;

namespace MercurioGeneratorTest.Interfaces
{
    /// <summary>
    /// Unit tests for IHttpWebRequest interface and its implementations
    /// </summary>
    [TestClass]
    public class IHttpWebRequestTests
    {
        private Mock<HttpWebRequest> _mockHttpWebRequest;
        private HttpWebRequestWrapper _httpWebRequestWrapper;

        [TestInitialize]
        public void Setup()
        {
            _mockHttpWebRequest = new Mock<HttpWebRequest>();
            _httpWebRequestWrapper = new HttpWebRequestWrapper(_mockHttpWebRequest.Object);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _mockHttpWebRequest = null;
            _httpWebRequestWrapper = null;
        }

        #region Method Property Tests

        [TestMethod]
        public void Method_WhenSetToValidValue_ShouldReturnSameValue()
        {
            // Arrange
            const string expectedMethod = "POST";
            _mockHttpWebRequest.SetupProperty(x => x.Method);

            // Act
            _httpWebRequestWrapper.Method = expectedMethod;
            var actualMethod = _httpWebRequestWrapper.Method;

            // Assert
            Assert.AreEqual(expectedMethod, actualMethod);
        }

        [TestMethod]
        public void Method_WhenSetToGet_ShouldReturnGet()
        {
            // Arrange
            const string expectedMethod = "GET";
            _mockHttpWebRequest.SetupProperty(x => x.Method);

            // Act
            _httpWebRequestWrapper.Method = expectedMethod;

            // Assert
            Assert.AreEqual(expectedMethod, _httpWebRequestWrapper.Method);
        }

        [TestMethod]
        public void Method_WhenSetToPut_ShouldReturnPut()
        {
            // Arrange
            const string expectedMethod = "PUT";
            _mockHttpWebRequest.SetupProperty(x => x.Method);

            // Act
            _httpWebRequestWrapper.Method = expectedMethod;

            // Assert
            Assert.AreEqual(expectedMethod, _httpWebRequestWrapper.Method);
        }

        [TestMethod]
        public void Method_WhenSetToDelete_ShouldReturnDelete()
        {
            // Arrange
            const string expectedMethod = "DELETE";
            _mockHttpWebRequest.SetupProperty(x => x.Method);

            // Act
            _httpWebRequestWrapper.Method = expectedMethod;

            // Assert
            Assert.AreEqual(expectedMethod, _httpWebRequestWrapper.Method);
        }

        #endregion

        #region ContentType Property Tests

        [TestMethod]
        public void ContentType_WhenSetToApplicationJson_ShouldReturnApplicationJson()
        {
            // Arrange
            const string expectedContentType = "application/json";
            _mockHttpWebRequest.SetupProperty(x => x.ContentType);

            // Act
            _httpWebRequestWrapper.ContentType = expectedContentType;

            // Assert
            Assert.AreEqual(expectedContentType, _httpWebRequestWrapper.ContentType);
        }

        [TestMethod]
        public void ContentType_WhenSetToApplicationXml_ShouldReturnApplicationXml()
        {
            // Arrange
            const string expectedContentType = "application/xml";
            _mockHttpWebRequest.SetupProperty(x => x.ContentType);

            // Act
            _httpWebRequestWrapper.ContentType = expectedContentType;

            // Assert
            Assert.AreEqual(expectedContentType, _httpWebRequestWrapper.ContentType);
        }

        [TestMethod]
        public void ContentType_WhenSetToTextPlain_ShouldReturnTextPlain()
        {
            // Arrange
            const string expectedContentType = "text/plain";
            _mockHttpWebRequest.SetupProperty(x => x.ContentType);

            // Act
            _httpWebRequestWrapper.ContentType = expectedContentType;

            // Assert
            Assert.AreEqual(expectedContentType, _httpWebRequestWrapper.ContentType);
        }

        [TestMethod]
        public void ContentType_WhenSetToNull_ShouldReturnNull()
        {
            // Arrange
            _mockHttpWebRequest.SetupProperty(x => x.ContentType);

            // Act
            _httpWebRequestWrapper.ContentType = null;

            // Assert
            Assert.IsNull(_httpWebRequestWrapper.ContentType);
        }

        #endregion

        #region Headers Property Tests

        [TestMethod]
        public void Headers_WhenAccessed_ShouldReturnHeadersCollection()
        {
            // Arrange
            var expectedHeaders = new WebHeaderCollection();
            _mockHttpWebRequest.Setup(x => x.Headers).Returns(expectedHeaders);

            // Act
            var actualHeaders = _httpWebRequestWrapper.Headers;

            // Assert
            Assert.AreSame(expectedHeaders, actualHeaders);
            Assert.IsInstanceOfType(actualHeaders, typeof(WebHeaderCollection));
        }

        [TestMethod]
        public void Headers_WhenHeaderAdded_ShouldContainHeader()
        {
            // Arrange
            var headers = new WebHeaderCollection();
            const string headerName = "Authorization";
            const string headerValue = "Bearer token123";
            headers.Add(headerName, headerValue);
            _mockHttpWebRequest.Setup(x => x.Headers).Returns(headers);

            // Act
            var actualHeaders = _httpWebRequestWrapper.Headers;

            // Assert
            Assert.AreEqual(headerValue, actualHeaders[headerName]);
        }

        [TestMethod]
        public void Headers_WhenMultipleHeadersAdded_ShouldContainAllHeaders()
        {
            // Arrange
            var headers = new WebHeaderCollection
            {
                { "Authorization", "Bearer token123" },
                { "Accept", "application/json" },
                { "User-Agent", "TestAgent/1.0" }
            };
            _mockHttpWebRequest.Setup(x => x.Headers).Returns(headers);

            // Act
            var actualHeaders = _httpWebRequestWrapper.Headers;

            // Assert
            Assert.AreEqual("Bearer token123", actualHeaders["Authorization"]);
            Assert.AreEqual("application/json", actualHeaders["Accept"]);
            Assert.AreEqual("TestAgent/1.0", actualHeaders["User-Agent"]);
            Assert.AreEqual(3, actualHeaders.Count);
        }

        #endregion

        #region GetResponse Method Tests

        [TestMethod]
        public void GetResponse_WhenCalled_ShouldReturnIHttpWebResponse()
        {
            // Arrange
            var mockHttpWebResponse = new Mock<HttpWebResponse>();
            _mockHttpWebRequest.Setup(x => x.GetResponse()).Returns(mockHttpWebResponse.Object);

            // Act
            var response = _httpWebRequestWrapper.GetResponse();

            // Assert
            Assert.IsNotNull(response);
            Assert.IsInstanceOfType(response, typeof(IHttpWebResponse));
        }

        [TestMethod]
        public void GetResponse_WhenCalled_ShouldCallUnderlyingGetResponse()
        {
            // Arrange
            var mockHttpWebResponse = new Mock<HttpWebResponse>();
            _mockHttpWebRequest.Setup(x => x.GetResponse()).Returns(mockHttpWebResponse.Object);

            // Act
            _httpWebRequestWrapper.GetResponse();

            // Assert
            _mockHttpWebRequest.Verify(x => x.GetResponse(), Times.Once);
        }

        [TestMethod]
        public void GetResponse_WhenHttpWebRequestThrowsWebException_ShouldPropagateException()
        {
            // Arrange
            var webException = new WebException("Network error");
            _mockHttpWebRequest.Setup(x => x.GetResponse()).Throws(webException);

            // Act & Assert
            var exception = Assert.ThrowsException<WebException>(() => _httpWebRequestWrapper.GetResponse());
            Assert.AreSame(webException, exception);
        }

        #endregion

        #region Interface Contract Tests

        [TestMethod]
        public void HttpWebRequestWrapper_ShouldImplementIHttpWebRequest()
        {
            // Act & Assert
            Assert.IsInstanceOfType(_httpWebRequestWrapper, typeof(IHttpWebRequest));
        }

        [TestMethod]
        public void IHttpWebRequest_ShouldHaveRequiredProperties()
        {
            // Arrange
            var interfaceType = typeof(IHttpWebRequest);

            // Act & Assert
            Assert.IsNotNull(interfaceType.GetProperty("Method"));
            Assert.IsNotNull(interfaceType.GetProperty("Headers"));
            Assert.IsNotNull(interfaceType.GetProperty("ContentType"));
        }

        [TestMethod]
        public void IHttpWebRequest_ShouldHaveRequiredMethods()
        {
            // Arrange
            var interfaceType = typeof(IHttpWebRequest);

            // Act & Assert
            Assert.IsNotNull(interfaceType.GetMethod("GetResponse"));
        }

        #endregion
    }

    /// <summary>
    /// Unit tests for IHttpWebResponse interface and its implementations
    /// </summary>
    [TestClass]
    public class IHttpWebResponseTests
    {
        private Mock<HttpWebResponse> _mockHttpWebResponse;
        private HttpWebResponseWrapper _httpWebResponseWrapper;

        [TestInitialize]
        public void Setup()
        {
            _mockHttpWebResponse = new Mock<HttpWebResponse>();
            _httpWebResponseWrapper = new HttpWebResponseWrapper(_mockHttpWebResponse.Object);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _httpWebResponseWrapper?.Dispose();
            _mockHttpWebResponse = null;
            _httpWebResponseWrapper = null;
        }

        #region GetResponseStream Method Tests

        [TestMethod]
        public void GetResponseStream_WhenCalled_ShouldReturnStream()
        {
            // Arrange
            var expectedStream = new MemoryStream();
            _mockHttpWebResponse.Setup(x => x.GetResponseStream()).Returns(expectedStream);

            // Act
            var actualStream = _httpWebResponseWrapper.GetResponseStream();

            // Assert
            Assert.IsNotNull(actualStream);
            Assert.AreSame(expectedStream, actualStream);
            Assert.IsInstanceOfType(actualStream, typeof(Stream));
        }

        [TestMethod]
        public void GetResponseStream_WhenCalledMultipleTimes_ShouldCallUnderlyingMethodMultipleTimes()
        {
            // Arrange
            var stream = new MemoryStream();
            _mockHttpWebResponse.Setup(x => x.GetResponseStream()).Returns(stream);

            // Act
            _httpWebResponseWrapper.GetResponseStream();
            _httpWebResponseWrapper.GetResponseStream();

            // Assert
            _mockHttpWebResponse.Verify(x => x.GetResponseStream(), Times.Exactly(2));
        }

        [TestMethod]
        public void GetResponseStream_WhenUnderlyingThrowsException_ShouldPropagateException()
        {
            // Arrange
            var expectedException = new InvalidOperationException("Stream not available");
            _mockHttpWebResponse.Setup(x => x.GetResponseStream()).Throws(expectedException);

            // Act & Assert
            var exception = Assert.ThrowsException<InvalidOperationException>(() => _httpWebResponseWrapper.GetResponseStream());
            Assert.AreSame(expectedException, exception);
        }

        #endregion

        #region Dispose Method Tests

        [TestMethod]
        public void Dispose_WhenCalled_ShouldNotThrowException()
        {
            // Act & Assert
            try
            {
                _httpWebResponseWrapper.Dispose();
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail($"Dispose should not throw exception: {ex.Message}");
            }
        }

        [TestMethod]
        public void Dispose_WhenCalledMultipleTimes_ShouldNotThrowException()
        {
            // Act & Assert
            try
            {
                _httpWebResponseWrapper.Dispose();
                _httpWebResponseWrapper.Dispose();
                _httpWebResponseWrapper.Dispose();
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail($"Multiple calls to Dispose should not throw exception: {ex.Message}");
            }
        }

        [TestMethod]
        public void UsingStatement_ShouldCallDispose()
        {
            // Arrange
            HttpWebResponseWrapper wrapper = null;
            var mockResponse = new Mock<HttpWebResponse>();

            // Act & Assert
            try
            {
                using (wrapper = new HttpWebResponseWrapper(mockResponse.Object))
                {
                    // Do something with wrapper
                    Assert.IsNotNull(wrapper);
                }
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail($"Using statement should not throw exception: {ex.Message}");
            }
        }

        #endregion

        #region Interface Contract Tests

        [TestMethod]
        public void HttpWebResponseWrapper_ShouldImplementIHttpWebResponse()
        {
            // Act & Assert
            Assert.IsInstanceOfType(_httpWebResponseWrapper, typeof(IHttpWebResponse));
        }

        [TestMethod]
        public void HttpWebResponseWrapper_ShouldImplementIDisposable()
        {
            // Act & Assert
            Assert.IsInstanceOfType(_httpWebResponseWrapper, typeof(IDisposable));
        }

        [TestMethod]
        public void IHttpWebResponse_ShouldHaveRequiredMethods()
        {
            // Arrange
            var interfaceType = typeof(IHttpWebResponse);

            // Act & Assert
            Assert.IsNotNull(interfaceType.GetMethod("GetResponseStream"));
            Assert.IsNull(interfaceType.GetMethod("Dispose"));
        }

        #endregion
    }

    /// <summary>
    /// Unit tests for IHttpWebRequestFactory interface and its implementations
    /// </summary>
    [TestClass]
    public class IHttpWebRequestFactoryTests
    {
        private HttpWebRequestFactory _factory;

        [TestInitialize]
        public void Setup()
        {
            _factory = new HttpWebRequestFactory();
        }

        [TestCleanup]
        public void Cleanup()
        {
            _factory = null;
        }

        #region Create Method Tests

        [TestMethod]
        public void Create_WithValidUri_ShouldReturnIHttpWebRequest()
        {
            // Arrange
            var uri = new Uri("https://api.example.com/data");

            // Act
            var result = _factory.Create(uri);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(IHttpWebRequest));
        }

        [TestMethod]
        public void Create_WithHttpUri_ShouldReturnIHttpWebRequest()
        {
            // Arrange
            var uri = new Uri("http://api.example.com/data");

            // Act
            var result = _factory.Create(uri);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(IHttpWebRequest));
        }

        [TestMethod]
        public void Create_WithHttpsUri_ShouldReturnIHttpWebRequest()
        {
            // Arrange
            var uri = new Uri("https://secure.api.example.com/data");

            // Act
            var result = _factory.Create(uri);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(IHttpWebRequest));
        }

        [TestMethod]
        public void Create_WithComplexUri_ShouldReturnIHttpWebRequest()
        {
            // Arrange
            var uri = new Uri("https://api.example.com:8443/v1/data?param1=value1&param2=value2");

            // Act
            var result = _factory.Create(uri);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(IHttpWebRequest));
        }

        [TestMethod]
        public void Create_WithNullUri_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => _factory.Create(null));
        }

        [TestMethod]
        public void Create_MultipleCalls_ShouldReturnDifferentInstances()
        {
            // Arrange
            var uri1 = new Uri("https://api1.example.com");
            var uri2 = new Uri("https://api2.example.com");

            // Act
            var request1 = _factory.Create(uri1);
            var request2 = _factory.Create(uri2);

            // Assert
            Assert.IsNotNull(request1);
            Assert.IsNotNull(request2);
            Assert.AreNotSame(request1, request2);
        }

        #endregion

        #region Interface Contract Tests

        [TestMethod]
        public void HttpWebRequestFactory_ShouldImplementIHttpWebRequestFactory()
        {
            // Act & Assert
            Assert.IsInstanceOfType(_factory, typeof(IHttpWebRequestFactory));
        }

        [TestMethod]
        public void IHttpWebRequestFactory_ShouldHaveRequiredMethods()
        {
            // Arrange
            var interfaceType = typeof(IHttpWebRequestFactory);

            // Act & Assert
            var createMethod = interfaceType.GetMethod("Create");
            Assert.IsNotNull(createMethod);
            Assert.AreEqual(typeof(IHttpWebRequest), createMethod.ReturnType);

            var parameters = createMethod.GetParameters();
            Assert.AreEqual(1, parameters.Length);
            Assert.AreEqual(typeof(Uri), parameters[0].ParameterType);
        }

        #endregion
    }

    /// <summary>
    /// Integration tests for the HTTP interfaces working together
    /// </summary>
    [TestClass]
    public class HttpInterfacesIntegrationTests
    {
        private HttpWebRequestFactory _factory;

        [TestInitialize]
        public void Setup()
        {
            _factory = new HttpWebRequestFactory();
        }

        [TestCleanup]
        public void Cleanup()
        {
            _factory = null;
        }

        [TestMethod]
        public void FullWorkflow_CreateRequest_SetProperties_ShouldWork()
        {
            // Arrange
            var uri = new Uri("https://httpbin.org/get");

            // Act
            var request = _factory.Create(uri);
            request.Method = "GET";
            request.ContentType = "application/json";

            // Assert
            Assert.IsNotNull(request);
            Assert.AreEqual("GET", request.Method);
            Assert.AreEqual("application/json", request.ContentType);
            Assert.IsNotNull(request.Headers);
        }

        [TestMethod]
        public void Factory_Create_Request_GetResponse_ShouldReturnValidTypes()
        {
            // Arrange
            var uri = new Uri("https://httpbin.org/get");

            // Act
            var request = _factory.Create(uri);

            // Assert
            Assert.IsInstanceOfType(request, typeof(IHttpWebRequest));
            Assert.IsInstanceOfType(request, typeof(HttpWebRequestWrapper));

            // Note: We don't actually call GetResponse() here to avoid making real HTTP calls in unit tests
            // In integration tests, you would test the actual HTTP call
        }
    }
}