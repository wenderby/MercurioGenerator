using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class LoginTest
    {
        [TestMethod]
        public void Login_Properties_SetCorrectly()
        {
            // Arrange
            var login = new Login.Login
            {
                id = "12345",
                user_id = "user_001",
                account_id = "account_001",
                unique_id = "unique_001",
                created_at = "2024-12-10T12:00:00",
                sis_user_id = "sis_001",
                integration_id = "integration_001",
                authentication_provider_id = "auth_provider_001"
            };

            // Act & Assert
            Assert.AreEqual("12345", login.id);
            Assert.AreEqual("user_001", login.user_id);
            Assert.AreEqual("account_001", login.account_id);
            Assert.AreEqual("unique_001", login.unique_id);
            Assert.AreEqual("2024-12-10T12:00:00", login.created_at);
            Assert.AreEqual("sis_001", login.sis_user_id);
            Assert.AreEqual("integration_001", login.integration_id);
            Assert.AreEqual("auth_provider_001", login.authentication_provider_id);
        }

        [TestMethod]
        public void Login_Properties_DefaultInitialization()
        {
            // Arrange
            var login = new Login.Login();

            // Act & Assert
            Assert.IsNull(login.id);
            Assert.IsNull(login.user_id);
            Assert.IsNull(login.account_id);
            Assert.IsNull(login.unique_id);
            Assert.IsNull(login.created_at);
            Assert.IsNull(login.sis_user_id);
            Assert.IsNull(login.integration_id);
            Assert.IsNull(login.authentication_provider_id);
        }
    }
}
