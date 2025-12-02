using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class ContentMigrationTest
    {
        [TestMethod]
        public void ContentMigration_Properties_SetCorrectly()
        {
            // Arrange
            var settings = new Settings.Settings
            {
                source_course_id = 1 ,
                source_course_name = "ExampleValue",
                source_course_html_url = "ExampleValue" 
            };

            var contentMigration = new ContentMigration.ContentMigration
            {
                id = 1,
                user_id = 123,
                workflow_state = "completed",
                started_at = "2024-12-10T08:00:00Z",
                finished_at = "2024-12-10T09:00:00Z",
                migration_type = "import",
                created_at = "2024-12-09T10:00:00Z",
                migration_issues_url = "http://example.com/issues",
                migration_issues_count = 5,
                settings = settings,
                progress_url = "http://example.com/progress",
                migration_type_title = "Import Migration"
            };

            // Act & Assert
            Assert.AreEqual(1, contentMigration.id);
            Assert.AreEqual(123, contentMigration.user_id);
            Assert.AreEqual("completed", contentMigration.workflow_state);
            Assert.AreEqual("2024-12-10T08:00:00Z", contentMigration.started_at);
            Assert.AreEqual("2024-12-10T09:00:00Z", contentMigration.finished_at);
            Assert.AreEqual("import", contentMigration.migration_type);
            Assert.AreEqual("2024-12-09T10:00:00Z", contentMigration.created_at);
            Assert.AreEqual("http://example.com/issues", contentMigration.migration_issues_url);
            Assert.AreEqual(5, contentMigration.migration_issues_count);
            Assert.IsNotNull(contentMigration.settings);
            Assert.AreEqual(1, contentMigration.settings.source_course_id); // Reemplaza con propiedades reales.
            Assert.AreEqual("ExampleValue", contentMigration.settings.source_course_name); // Reemplaza con propiedades reales.
            Assert.AreEqual("ExampleValue", contentMigration.settings.source_course_html_url); // Reemplaza con propiedades reales.
            Assert.AreEqual("http://example.com/progress", contentMigration.progress_url);
            Assert.AreEqual("Import Migration", contentMigration.migration_type_title);
        }

        [TestMethod]
        public void ContentMigration_Properties_DefaultInitialization()
        {
            // Arrange
            var contentMigration = new ContentMigration.ContentMigration();

            // Act & Assert
            Assert.AreEqual(0, contentMigration.id);
            Assert.AreEqual(0, contentMigration.user_id);
            Assert.IsNull(contentMigration.workflow_state);
            Assert.IsNull(contentMigration.started_at);
            Assert.IsNull(contentMigration.finished_at);
            Assert.IsNull(contentMigration.migration_type);
            Assert.IsNull(contentMigration.created_at);
            Assert.IsNull(contentMigration.migration_issues_url);
            Assert.AreEqual(0, contentMigration.migration_issues_count);
            Assert.IsNull(contentMigration.settings);
            Assert.IsNull(contentMigration.progress_url);
            Assert.IsNull(contentMigration.migration_type_title);
        }
    }
}
