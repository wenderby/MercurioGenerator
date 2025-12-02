using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Elumen
{
    [TestClass]
    public class AuthTest
    {
        [TestMethod]
        public void Auth_Properties_SetCorrectly()
        {
            // Arrange
            var auth = new Auth.Auth
            {
                clientId = "testClientId",
                apiKey = "testApiKey"
            };

            // Act & Assert
            Assert.AreEqual("testClientId", auth.clientId);
            Assert.AreEqual("testApiKey", auth.apiKey);
        }
    }
}
