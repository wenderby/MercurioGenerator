using MercurioGenerator.Classes;
using MercurioGenerator.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;

namespace MercurioGeneratorTest.Interfaces
{
    /// <summary>
    /// Simple interface validation tests that don't require mocking
    /// </summary>
    [TestClass]
    public class SimpleInterfaceValidationTests
    {
        [TestMethod]
        public void IHttpWebRequest_InterfaceDefinition_ShouldHaveCorrectMembers()
        {
            // Arrange
            var interfaceType = typeof(IHttpWebRequest);

            // Act & Assert
            Assert.IsNotNull(interfaceType.GetProperty("Method"));
            Assert.IsNotNull(interfaceType.GetProperty("Headers")); 
            Assert.IsNotNull(interfaceType.GetProperty("ContentType"));
            Assert.IsNotNull(interfaceType.GetMethod("GetResponse"));
            
            // Verify property types
            Assert.AreEqual(typeof(string), interfaceType.GetProperty("Method").PropertyType);
            Assert.AreEqual(typeof(WebHeaderCollection), interfaceType.GetProperty("Headers").PropertyType);
            Assert.AreEqual(typeof(string), interfaceType.GetProperty("ContentType").PropertyType);
            Assert.AreEqual(typeof(IHttpWebResponse), interfaceType.GetMethod("GetResponse").ReturnType);
        }

        [TestMethod]
        public void IHttpWebResponse_InterfaceDefinition_ShouldHaveCorrectMembers()
        {
            // Arrange
            var interfaceType = typeof(IHttpWebResponse);

            // Act & Assert
            Assert.IsNotNull(interfaceType.GetMethod("GetResponseStream"));
            Assert.IsNull(interfaceType.GetMethod("Dispose"));
            
            // Verify return types
            Assert.AreEqual(typeof(System.IO.Stream), interfaceType.GetMethod("GetResponseStream").ReturnType);
        }

        [TestMethod]
        public void IHttpWebRequestFactory_InterfaceDefinition_ShouldHaveCorrectMembers()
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

        [TestMethod]
        public void HttpWebRequestWrapper_ShouldImplementIHttpWebRequest()
        {
            // Arrange
            var wrapperType = typeof(HttpWebRequestWrapper);

            // Act & Assert
            Assert.IsTrue(typeof(IHttpWebRequest).IsAssignableFrom(wrapperType));
        }

        [TestMethod]
        public void HttpWebResponseWrapper_ShouldImplementIHttpWebResponse()
        {
            // Arrange
            var wrapperType = typeof(HttpWebResponseWrapper);

            // Act & Assert
            Assert.IsTrue(typeof(IHttpWebResponse).IsAssignableFrom(wrapperType));
            Assert.IsTrue(typeof(IDisposable).IsAssignableFrom(wrapperType));
        }

        [TestMethod]
        public void HttpWebRequestFactory_ShouldImplementIHttpWebRequestFactory()
        {
            // Arrange
            var factoryType = typeof(HttpWebRequestFactory);

            // Act & Assert
            Assert.IsTrue(typeof(IHttpWebRequestFactory).IsAssignableFrom(factoryType));
        }

        [TestMethod]
        public void HttpWebRequestFactory_Create_WithValidUri_ShouldNotThrow()
        {
            // Arrange
            var factory = new HttpWebRequestFactory();
            var uri = new Uri("https://httpbin.org/get");

            // Act & Assert
            try
            {
                var request = factory.Create(uri);
                Assert.IsNotNull(request);
                Assert.IsInstanceOfType(request, typeof(IHttpWebRequest));
            }
            catch (Exception ex)
            {
                Assert.Fail($"Factory.Create should not throw exception: {ex.Message}");
            }
        }

        [TestMethod]
        public void HttpWebRequestFactory_Create_WithNullUri_ShouldThrowArgumentNullException()
        {
            // Arrange
            var factory = new HttpWebRequestFactory();

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => factory.Create(null));
        }
    }
}