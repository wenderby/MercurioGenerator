using MercurioGenerator.Classes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace MercurioGeneratorTest.Classes
{
    /// <summary>
    /// Unit tests for HttpClientFactory class
    /// </summary>
    [TestClass]
    public class HttpClientFactoryTest
    {
        [TestMethod]
        public void GetClient_WhenCalled_ShouldReturnHttpClient()
        {
            // Act
            var client = HttpClientFactory.GetClient();

            // Assert
            Assert.IsNotNull(client);
            Assert.IsInstanceOfType(client, typeof(HttpClient));
        }

        [TestMethod]
        public void GetClient_WhenCalledMultipleTimes_ShouldReturnSameInstance()
        {
            // Act
            var client1 = HttpClientFactory.GetClient();
            var client2 = HttpClientFactory.GetClient();

            // Assert
            Assert.AreSame(client1, client2);
        }

        [TestMethod]
        public void GetClient_ShouldHaveCorrectMaxResponseContentBufferSize()
        {
            // Act
            var client = HttpClientFactory.GetClient();

            // Assert
            Assert.AreEqual(65536000, client.MaxResponseContentBufferSize);
        }

        [TestMethod]
        public void HttpClientFactory_ShouldBeStaticClass()
        {
            // Arrange
            var type = typeof(HttpClientFactory);

            // Act & Assert
            Assert.IsTrue(type.IsClass);
            Assert.IsTrue(type.IsSealed); // Static classes are sealed
            Assert.IsTrue(type.IsAbstract); // Static classes are abstract
        }

        [TestMethod]
        public void GetClient_ShouldReturnClientWithDefaultTimeout()
        {
            // Act
            var client = HttpClientFactory.GetClient();

            // Assert
            Assert.IsTrue(client.Timeout.TotalMilliseconds > 0);
        }
    }
}