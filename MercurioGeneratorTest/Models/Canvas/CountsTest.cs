using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class CountsTest
    {
        [TestMethod]
        public void Counts_Properties_SetCorrectly()
        {
            // Arrange
            var counts = new Counts.Counts
            {
                change_sis_ids = 10,
                accounts = 5,
                terms = 3,
                abstract_courses = 7,
                courses = 15,
                sections = 12,
                xlists = 8,
                users = 20,
                enrollments = 50,
                admins = 2,
                group_categories = 4,
                groups = 6,
                group_memberships = 30,
                grade_publishing_results = 9,
                user_observers = 11,
                error_count = 0,
                warning_count = 1
            };

            // Act & Assert
            Assert.AreEqual(10, counts.change_sis_ids);
            Assert.AreEqual(5, counts.accounts);
            Assert.AreEqual(3, counts.terms);
            Assert.AreEqual(7, counts.abstract_courses);
            Assert.AreEqual(15, counts.courses);
            Assert.AreEqual(12, counts.sections);
            Assert.AreEqual(8, counts.xlists);
            Assert.AreEqual(20, counts.users);
            Assert.AreEqual(50, counts.enrollments);
            Assert.AreEqual(2, counts.admins);
            Assert.AreEqual(4, counts.group_categories);
            Assert.AreEqual(6, counts.groups);
            Assert.AreEqual(30, counts.group_memberships);
            Assert.AreEqual(9, counts.grade_publishing_results);
            Assert.AreEqual(11, counts.user_observers);
            Assert.AreEqual(0, counts.error_count);
            Assert.AreEqual(1, counts.warning_count);
        }

        [TestMethod]
        public void Counts_Properties_DefaultInitialization()
        {
            // Arrange
            var counts = new Counts.Counts();

            // Act & Assert
            Assert.AreEqual(0, counts.change_sis_ids);
            Assert.AreEqual(0, counts.accounts);
            Assert.AreEqual(0, counts.terms);
            Assert.AreEqual(0, counts.abstract_courses);
            Assert.AreEqual(0, counts.courses);
            Assert.AreEqual(0, counts.sections);
            Assert.AreEqual(0, counts.xlists);
            Assert.AreEqual(0, counts.users);
            Assert.AreEqual(0, counts.enrollments);
            Assert.AreEqual(0, counts.admins);
            Assert.AreEqual(0, counts.group_categories);
            Assert.AreEqual(0, counts.groups);
            Assert.AreEqual(0, counts.group_memberships);
            Assert.AreEqual(0, counts.grade_publishing_results);
            Assert.AreEqual(0, counts.user_observers);
            Assert.AreEqual(0, counts.error_count);
            Assert.AreEqual(0, counts.warning_count);
        }
    }
}
