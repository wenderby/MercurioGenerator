using CourseCanvas;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class CourseCanvasTest
    {
        [TestMethod]
        public void CourseCanvas_Properties_SetCorrectly()
        {
            // Arrange
            var courseCanvas = new CourseCanvas.CourseCanvas
            {
                id = "C101",
                created_at = "2024-12-10T10:00:00Z",
                name = "Mathematics",
                course_code = "MATH101",
                start_at = "2024-01-15T08:00:00Z",
                end_at = "2024-06-15T18:00:00Z",
                sis_course_id = "MATH-2024"
            };

            // Act & Assert
            Assert.AreEqual("C101", courseCanvas.id);
            Assert.AreEqual("2024-12-10T10:00:00Z", courseCanvas.created_at);
            Assert.AreEqual("Mathematics", courseCanvas.name);
            Assert.AreEqual("MATH101", courseCanvas.course_code);
            Assert.AreEqual("2024-01-15T08:00:00Z", courseCanvas.start_at);
            Assert.AreEqual("2024-06-15T18:00:00Z", courseCanvas.end_at);
            Assert.AreEqual("MATH-2024", courseCanvas.sis_course_id);
        }

        [TestMethod]
        public void CourseCanvas_Properties_DefaultInitialization()
        {
            // Arrange
            var courseCanvas = new CourseCanvas.CourseCanvas();

            // Act & Assert
            Assert.IsNull(courseCanvas.id);
            Assert.IsNull(courseCanvas.created_at);
            Assert.IsNull(courseCanvas.name);
            Assert.IsNull(courseCanvas.course_code);
            Assert.IsNull(courseCanvas.start_at);
            Assert.IsNull(courseCanvas.end_at);
            Assert.IsNull(courseCanvas.sis_course_id);
        }
    }

    [TestClass]
    public class CoursesCanvasTests
    {
        [TestMethod]
        public void CoursesCanvas_Results_SetCorrectly()
        {
            // Arrange
            var course1 = new CourseCanvas.CourseCanvas
            {
                id = "C101",
                created_at = "2024-12-10T10:00:00Z",
                name = "Mathematics",
                course_code = "MATH101",
                start_at = "2024-01-15T08:00:00Z",
                end_at = "2024-06-15T18:00:00Z",
                sis_course_id = "MATH-2024"
            };

            var course2 = new CourseCanvas.CourseCanvas
            {
                id = "C102",
                created_at = "2024-12-11T11:00:00Z",
                name = "Physics",
                course_code = "PHYS101",
                start_at = "2024-02-01T09:00:00Z",
                end_at = "2024-07-01T17:00:00Z",
                sis_course_id = "PHYS-2024"
            };

            var coursesCanvas = new CoursesCanvas
            {
                results = new[] { course1, course2 }
            };

            // Act & Assert
            Assert.IsNotNull(coursesCanvas.results);
            Assert.AreEqual(2, coursesCanvas.results.Length);

            Assert.AreEqual("C101", coursesCanvas.results[0].id);
            Assert.AreEqual("Mathematics", coursesCanvas.results[0].name);
            Assert.AreEqual("C102", coursesCanvas.results[1].id);
            Assert.AreEqual("Physics", coursesCanvas.results[1].name);
        }

        [TestMethod]
        public void CoursesCanvas_Results_DefaultInitialization()
        {
            // Arrange
            var coursesCanvas = new CoursesCanvas();

            // Act & Assert
            Assert.IsNull(coursesCanvas.results);
        }
    }
}
