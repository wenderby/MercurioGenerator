using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class ImportTest
    {
        [TestMethod]
        public void Import_Properties_SetCorrectly()
        {
            // Arrange
            var data = new Data.Data
            {
                import_type = "Full",
                downloadable_attachment_ids = new int[] { 1, 2, 3 },
                supplied_batches = new[] { "batch1", "batch2" },
                counts = new Counts.Counts
                {
                    accounts = 100,
                    courses = 50,
                    users = 200
                },
                running_immediately = true,
                completed_importers = new[] { "importer1", "importer2" },
                statistics = new Statistics.Statistics
                {
                    total_state_changes = 10
                }
            };

            var import = new Import.Import
            {
                id = "123",
                created_at = "2024-12-10T12:00:00",
                started_at = "2024-12-10T12:30:00",
                ended_at = "2024-12-10T13:00:00",
                updated_at = "2024-12-10T13:30:00",
                progress = 75,
                workflow_state = "In Progress",
                data = data
            };

            // Act & Assert
            Assert.AreEqual("123", import.id);
            Assert.AreEqual("2024-12-10T12:00:00", import.created_at);
            Assert.AreEqual("2024-12-10T12:30:00", import.started_at);
            Assert.AreEqual("2024-12-10T13:00:00", import.ended_at);
            Assert.AreEqual("2024-12-10T13:30:00", import.updated_at);
            Assert.AreEqual(75, import.progress);
            Assert.AreEqual("In Progress", import.workflow_state);
            Assert.IsNotNull(import.data);
            Assert.AreEqual("Full", import.data.import_type);
            Assert.AreEqual(3, import.data.downloadable_attachment_ids.Length);
            Assert.AreEqual(200, import.data.counts.users);
        }

        [TestMethod]
        public void Import_Properties_DefaultInitialization()
        {
            // Arrange
            var import = new Import.Import();

            // Act & Assert
            Assert.IsNull(import.id);
            Assert.IsNull(import.created_at);
            Assert.IsNull(import.started_at);
            Assert.IsNull(import.ended_at);
            Assert.IsNull(import.updated_at);
            Assert.AreEqual(0, import.progress);
            Assert.IsNull(import.workflow_state);
            Assert.IsNull(import.data);
        }
    }
}
