using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class BlueprintMigrationTest
    {
        [TestMethod]
        public void BlueprintMigration_Properties_SetCorrectly()
        {
            // Arrange
            var blueprintMigration = new BlueprintMigration.BlueprintMigration
            {
                id = "001",
                user_id = "12345",
                exports_started_at = "2024-12-10T08:00:00Z",
                imports_queued_at = "2024-12-10T08:15:00Z",
                workflow_state = "completed",
                created_at = "2024-12-09T10:00:00Z",
                imports_completed_at = "2024-12-10T09:00:00Z",
                comment = "Initial migration",
                template_id = "template_001"
            };

            // Act & Assert
            Assert.AreEqual("001", blueprintMigration.id);
            Assert.AreEqual("12345", blueprintMigration.user_id);
            Assert.AreEqual("2024-12-10T08:00:00Z", blueprintMigration.exports_started_at);
            Assert.AreEqual("2024-12-10T08:15:00Z", blueprintMigration.imports_queued_at);
            Assert.AreEqual("completed", blueprintMigration.workflow_state);
            Assert.AreEqual("2024-12-09T10:00:00Z", blueprintMigration.created_at);
            Assert.AreEqual("2024-12-10T09:00:00Z", blueprintMigration.imports_completed_at);
            Assert.AreEqual("Initial migration", blueprintMigration.comment);
            Assert.AreEqual("template_001", blueprintMigration.template_id);
        }

        [TestMethod]
        public void BlueprintMigration_Properties_DefaultInitialization()
        {
            // Arrange
            var blueprintMigration = new BlueprintMigration.BlueprintMigration();

            // Act & Assert
            Assert.IsNull(blueprintMigration.id);
            Assert.IsNull(blueprintMigration.user_id);
            Assert.IsNull(blueprintMigration.exports_started_at);
            Assert.IsNull(blueprintMigration.imports_queued_at);
            Assert.IsNull(blueprintMigration.workflow_state);
            Assert.IsNull(blueprintMigration.created_at);
            Assert.IsNull(blueprintMigration.imports_completed_at);
            Assert.IsNull(blueprintMigration.comment);
            Assert.IsNull(blueprintMigration.template_id);
        }
    }
}
