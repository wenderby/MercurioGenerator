using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class SettingsTest
    {
        [TestMethod]
        public void Settings_Properties_SetCorrectly()
        {
            // Arrange
            var settings = new Settings.Settings
            {
                source_course_id = 101,
                source_course_name = "Course Name",
                source_course_html_url = "https://www.example.com/course"
            };

            // Act & Assert
            Assert.AreEqual(101, settings.source_course_id);
            Assert.AreEqual("Course Name", settings.source_course_name);
            Assert.AreEqual("https://www.example.com/course", settings.source_course_html_url);
        }

        [TestMethod]
        public void Settings_Properties_DefaultInitialization()
        {
            // Arrange
            var settings = new Settings.Settings();

            // Act & Assert
            Assert.AreEqual(0, settings.source_course_id);
            Assert.IsNull(settings.source_course_name);
            Assert.IsNull(settings.source_course_html_url);
        }
    }
}
