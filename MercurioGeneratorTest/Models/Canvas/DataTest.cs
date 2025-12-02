using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class DataTest
    {
        [TestMethod]
        public void Data_Properties_SetCorrectly()
        {
            // Arrange
            var counts = new Counts.Counts
            {
                change_sis_ids = 5,
                accounts = 10
            };

            var statistics = new Statistics.Statistics
            {
                total_state_changes = 100
            };

            var data = new Data.Data
            {
                import_type = "TypeA",
                downloadable_attachment_ids = new[] { 1, 2, 3 },
                supplied_batches = new[] { "Batch1", "Batch2" },
                counts = counts,
                running_immediately = true,
                completed_importers = new[] { "Importer1", "Importer2" },
                statistics = statistics
            };

            // Act & Assert
            Assert.AreEqual("TypeA", data.import_type);
            Assert.IsTrue(data.downloadable_attachment_ids.SequenceEqual(new[] { 1, 2, 3 }));
            Assert.IsTrue(data.supplied_batches.SequenceEqual(new[] { "Batch1", "Batch2" }));
            Assert.AreEqual(counts, data.counts);
            Assert.IsTrue(data.running_immediately);
            Assert.IsTrue(data.completed_importers.SequenceEqual(new[] { "Importer1", "Importer2" }));
            Assert.AreEqual(statistics, data.statistics);
        }

        [TestMethod]
        public void Data_Properties_DefaultInitialization()
        {
            // Arrange
            var data = new Data.Data();

            // Act & Assert
            Assert.IsNull(data.import_type);
            Assert.IsNull(data.downloadable_attachment_ids);
            Assert.IsNull(data.supplied_batches);
            Assert.IsNull(data.counts);
            Assert.IsFalse(data.running_immediately);
            Assert.IsNull(data.completed_importers);
            Assert.IsNull(data.statistics);
        }
    }
}
