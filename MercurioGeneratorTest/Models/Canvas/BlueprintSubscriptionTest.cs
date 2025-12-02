using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class BlueprintSubscriptionTest
    {
        [TestMethod]
        public void BlueprintSubscription_Properties_SetCorrectly()
        {
            // Arrange
            var blueprintCourse = new BlueprintCourse.BlueprintCourse
            {
                id = "101",
                name = "Mathematics 101",
                course_code = "MATH101",
                sis_course_id = "MATH-2024",
                term_name = "Fall 2024"
            };

            var blueprintSubscription = new BlueprintSubscription.BlueprintSubscription
            {
                id = "001",
                template_id = "template_001",
                blueprint_course = blueprintCourse
            };

            // Act & Assert
            Assert.AreEqual("001", blueprintSubscription.id);
            Assert.AreEqual("template_001", blueprintSubscription.template_id);

            Assert.IsNotNull(blueprintSubscription.blueprint_course);
            Assert.AreEqual("101", blueprintSubscription.blueprint_course.id);
            Assert.AreEqual("Mathematics 101", blueprintSubscription.blueprint_course.name);
            Assert.AreEqual("MATH101", blueprintSubscription.blueprint_course.course_code);
            Assert.AreEqual("MATH-2024", blueprintSubscription.blueprint_course.sis_course_id);
            Assert.AreEqual("Fall 2024", blueprintSubscription.blueprint_course.term_name);
        }

        [TestMethod]
        public void BlueprintSubscription_Properties_DefaultInitialization()
        {
            // Arrange
            var blueprintSubscription = new BlueprintSubscription.BlueprintSubscription();

            // Act & Assert
            Assert.IsNull(blueprintSubscription.id);
            Assert.IsNull(blueprintSubscription.template_id);
            Assert.IsNull(blueprintSubscription.blueprint_course);
        }
    }
}
