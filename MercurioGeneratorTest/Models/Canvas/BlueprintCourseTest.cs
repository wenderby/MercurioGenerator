using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class BlueprintCourseTest
    {
        [TestMethod]
        public void BlueprintCourse_Properties_AssignedCorrectly()
        {
            // Arrange
            var blueprintCourse = new BlueprintCourse.BlueprintCourse
            {
                id = "123",
                name = "Math 101",
                course_code = "MTH101",
                sis_course_id = "SIS123",
                term_name = "Fall 2024"
            };

            // Act & Assert
            Assert.AreEqual("123", blueprintCourse.id);
            Assert.AreEqual("Math 101", blueprintCourse.name);
            Assert.AreEqual("MTH101", blueprintCourse.course_code);
            Assert.AreEqual("SIS123", blueprintCourse.sis_course_id);
            Assert.AreEqual("Fall 2024", blueprintCourse.term_name);
        }

        [TestMethod]
        public void BlueprintCourse_Properties_DefaultInitialization()
        {
            // Arrange
            var blueprintCourse = new BlueprintCourse.BlueprintCourse();

            // Act & Assert
            Assert.IsNull(blueprintCourse.id);
            Assert.IsNull(blueprintCourse.name);
            Assert.IsNull(blueprintCourse.course_code);
            Assert.IsNull(blueprintCourse.sis_course_id);
            Assert.IsNull(blueprintCourse.term_name);
        }
    }
}
