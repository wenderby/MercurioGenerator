using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class UserCanvasTest
    {
        [TestMethod]
        public void UserCanvas_Properties_SetCorrectly()
        {
            // Arrange
            var userCanvas = new UserCanvas.UserCanvas
            {
                id = "1",
                name = "John Doe",
                created_at = "2024-12-10T12:00:00",
                sortable_name = "Doe, John",
                short_name = "John",
                sis_user_id = "sis_123",
                integration_id = "integration_123",
                sis_import_id = "import_123",
                login_id = "login_123",
                avatar_url = "https://www.example.com/avatar.png",
                email = "john.doe@example.com",
                locale = "en_US",
                permissions = new Permissions.Permissions
                {
                    can_update_name = "true",
                    can_update_avatar = "false"
                }
            };

            // Act & Assert
            Assert.AreEqual("1", userCanvas.id);
            Assert.AreEqual("John Doe", userCanvas.name);
            Assert.AreEqual("2024-12-10T12:00:00", userCanvas.created_at);
            Assert.AreEqual("Doe, John", userCanvas.sortable_name);
            Assert.AreEqual("John", userCanvas.short_name);
            Assert.AreEqual("sis_123", userCanvas.sis_user_id);
            Assert.AreEqual("integration_123", userCanvas.integration_id);
            Assert.AreEqual("import_123", userCanvas.sis_import_id);
            Assert.AreEqual("login_123", userCanvas.login_id);
            Assert.AreEqual("https://www.example.com/avatar.png", userCanvas.avatar_url);
            Assert.AreEqual("john.doe@example.com", userCanvas.email);
            Assert.AreEqual("en_US", userCanvas.locale);
            Assert.AreEqual("true", userCanvas.permissions.can_update_name);
            Assert.AreEqual("false", userCanvas.permissions.can_update_avatar);
        }

        [TestMethod]
        public void UserCanvas_Properties_DefaultInitialization()
        {
            // Arrange
            var userCanvas = new UserCanvas.UserCanvas();

            // Act & Assert
            Assert.IsNull(userCanvas.id);
            Assert.IsNull(userCanvas.name);
            Assert.IsNull(userCanvas.created_at);
            Assert.IsNull(userCanvas.sortable_name);
            Assert.IsNull(userCanvas.short_name);
            Assert.IsNull(userCanvas.sis_user_id);
            Assert.IsNull(userCanvas.integration_id);
            Assert.IsNull(userCanvas.sis_import_id);
            Assert.IsNull(userCanvas.login_id);
            Assert.IsNull(userCanvas.avatar_url);
            Assert.IsNull(userCanvas.email);
            Assert.IsNull(userCanvas.locale);
            Assert.IsNull(userCanvas.permissions);
        }
    }
}
