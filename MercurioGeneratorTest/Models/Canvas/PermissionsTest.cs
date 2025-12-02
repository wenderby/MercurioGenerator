using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class PermissionsTest
    {
        [TestMethod]
        public void Permissions_Properties_SetCorrectly()
        {
            // Arrange
            var permissions = new Permissions.Permissions
            {
                can_update_name = "true",
                can_update_avatar = "false"
            };

            // Act & Assert
            Assert.AreEqual("true", permissions.can_update_name);
            Assert.AreEqual("false", permissions.can_update_avatar);
        }

        [TestMethod]
        public void Permissions_Properties_DefaultInitialization()
        {
            // Arrange
            var permissions = new Permissions.Permissions();

            // Act & Assert
            Assert.IsNull(permissions.can_update_name);
            Assert.IsNull(permissions.can_update_avatar);
        }
    }
}
