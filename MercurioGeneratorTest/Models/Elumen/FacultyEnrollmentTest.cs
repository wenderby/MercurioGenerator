using FacultyEnrollment;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Elumen
{
    [TestClass]
    public class FacultyEnrollmentTest
    {
        [TestMethod]
        public void FacultyEnrollmentBody_Properties_SetCorrectly()
        {
            // Arrange
            var facultyEnrollmentBody = new FacultyEnrollmentBody
            {
                personTechId = "tech123",
                sectionId = "section456"
            };

            // Act & Assert
            Assert.AreEqual("tech123", facultyEnrollmentBody.personTechId);
            Assert.AreEqual("section456", facultyEnrollmentBody.sectionId);
        }

        [TestMethod]
        public void FacultyEnrollmentBody_Properties_DefaultInitialization()
        {
            // Arrange
            var facultyEnrollmentBody = new FacultyEnrollmentBody();

            // Act & Assert
            Assert.IsNull(facultyEnrollmentBody.personTechId);
            Assert.IsNull(facultyEnrollmentBody.sectionId);
        }

        [TestMethod]
        public void FacultyEnrollment_Properties_SetCorrectly()
        {
            // Arrange
            var facultyEnrollment = new FacultyEnrollment.FacultyEnrollment
            {
                data = new DataElumen.DataElumen
                {
                    token = "abc123",
                    id = "id_456"
                },
                metadata = new MetaData.MetaData
                {
                    context = new ContextElumen.ContextElumen
                    {
                        originSystem = "System1",
                        timestamp = "2024-12-10T12:00:00",
                        traceId = "trace_123"
                    }
                }
            };

            // Act & Assert
            Assert.AreEqual("abc123", facultyEnrollment.data.token);
            Assert.AreEqual("id_456", facultyEnrollment.data.id);
            Assert.AreEqual("System1", facultyEnrollment.metadata.context.originSystem);
            Assert.AreEqual("2024-12-10T12:00:00", facultyEnrollment.metadata.context.timestamp);
            Assert.AreEqual("trace_123", facultyEnrollment.metadata.context.traceId);
        }

        [TestMethod]
        public void FacultyEnrollment_Properties_DefaultInitialization()
        {
            // Arrange
            var facultyEnrollment = new FacultyEnrollment.FacultyEnrollment();

            // Act & Assert
            Assert.IsNull(facultyEnrollment.data);
            Assert.IsNull(facultyEnrollment.metadata);
        }
    }
}
