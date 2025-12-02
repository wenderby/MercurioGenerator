using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class StatisticsTest
    {
        [TestMethod]
        public void Statistics_Properties_SetCorrectly()
        {
            // Arrange
            var resultado = new Resultado.Resultado
            {
                created = "2024-12-10T10:00:00Z",
                restored = "2024-12-11T11:00:00Z",
                deleted = "2024-12-12T12:00:00Z",
                success = true
            };

            var statistics = new Statistics.Statistics
            {
                total_state_changes = 50,
                Account = resultado,
                EnrollmentTerm = resultado,
                AbstractCourse = resultado,
                Course = resultado,
                CourseSection = resultado,
                GroupCategory = resultado,
                Group = resultado,
                Pseudonym = resultado,
                CommunicationChannel = resultado,
                Enrollment = resultado,
                GroupMembership = resultado,
                UserObserver = resultado,
                AccountUser = resultado
            };

            // Act & Assert
            Assert.AreEqual(50, statistics.total_state_changes);
            Assert.AreEqual(resultado, statistics.Account);
            Assert.AreEqual(resultado, statistics.EnrollmentTerm);
            Assert.AreEqual(resultado, statistics.AbstractCourse);
        }

        [TestMethod]
        public void Statistics_Properties_DefaultInitialization()
        {
            // Arrange
            var statistics = new Statistics.Statistics();

            // Act & Assert
            Assert.AreEqual(0, statistics.total_state_changes);
            Assert.IsNull(statistics.Account);
            Assert.IsNull(statistics.EnrollmentTerm);
            Assert.IsNull(statistics.AbstractCourse);
        }
    }
}
