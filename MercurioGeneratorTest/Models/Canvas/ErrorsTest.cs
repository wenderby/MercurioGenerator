using Errors;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Canvas
{
    [TestClass]
    public class ErrorsTest
    {
        [TestMethod]
        public void ErrorUser_Properties_SetCorrectly()
        {
            // Arrange
            var errorUser = new ErrorUser
            {
                attribute = "Email",
                type = "Invalid",
                message = "Invalid email address"
            };

            // Act & Assert
            Assert.AreEqual("Email", errorUser.attribute);
            Assert.AreEqual("Invalid", errorUser.type);
            Assert.AreEqual("Invalid email address", errorUser.message);
        }

        [TestMethod]
        public void ErrorUser_Properties_DefaultInitialization()
        {
            // Arrange
            var errorUser = new ErrorUser();

            // Act & Assert
            Assert.IsNull(errorUser.attribute);
            Assert.IsNull(errorUser.type);
            Assert.IsNull(errorUser.message);
        }
    }

    [TestClass]
    public class ErrorTests
    {
        [TestMethod]
        public void Error_Properties_SetCorrectly()
        {
            // Arrange
            var errorUser = new ErrorUser
            {
                attribute = "Email",
                type = "Invalid",
                message = "Invalid email address"
            };

            var error = new Error
            {
                sis_import_id = "12345",
                file = "data.csv",
                message = "Data error",
                row_info = "Row 10",
                row = "value1,value2,value3",
                error_code = "ERR001",
                sis_user_id = new[] { errorUser },
                unique_id = new[] { errorUser }
            };

            // Act & Assert
            Assert.AreEqual("12345", error.sis_import_id);
            Assert.AreEqual("data.csv", error.file);
            Assert.AreEqual("Data error", error.message);
            Assert.AreEqual("Row 10", error.row_info);
            Assert.AreEqual("value1,value2,value3", error.row);
            Assert.AreEqual("ERR001", error.error_code);
            Assert.AreEqual(1, error.sis_user_id.Length);
            Assert.AreEqual(1, error.unique_id.Length);
            Assert.AreEqual("Email", error.sis_user_id[0].attribute);
        }

        [TestMethod]
        public void Error_Properties_DefaultInitialization()
        {
            // Arrange
            var error = new Error();

            // Act & Assert
            Assert.IsNull(error.sis_import_id);
            Assert.IsNull(error.file);
            Assert.IsNull(error.message);
            Assert.IsNull(error.row_info);
            Assert.IsNull(error.row);
            Assert.IsNull(error.error_code);
            Assert.IsNull(error.sis_user_id);
            Assert.IsNull(error.unique_id);
        }
    }

    [TestClass]
    public class ErrorsUserTests
    {
        [TestMethod]
        public void ErrorsUser_Properties_SetCorrectly()
        {
            // Arrange
            var error = new Error
            {
                sis_import_id = "12345",
                file = "data.csv",
                message = "Data error"
            };

            var errorsUser = new ErrorsUser
            {
                errors = error
            };

            // Act & Assert
            Assert.AreEqual("12345", errorsUser.errors.sis_import_id);
            Assert.AreEqual("data.csv", errorsUser.errors.file);
            Assert.AreEqual("Data error", errorsUser.errors.message);
        }

        [TestMethod]
        public void ErrorsUser_Properties_DefaultInitialization()
        {
            // Arrange
            var errorsUser = new ErrorsUser();

            // Act & Assert
            Assert.IsNull(errorsUser.errors);
        }
    }

    [TestClass]
    public class ErrorsTests
    {
        [TestMethod]
        public void Errors_Properties_SetCorrectly()
        {
            // Arrange
            var errorUser = new ErrorUser
            {
                attribute = "Email",
                type = "Invalid",
                message = "Invalid email address"
            };

            var error = new Error
            {
                sis_import_id = "12345",
                file = "data.csv",
                message = "Data error",
                row_info = "Row 10",
                row = "value1,value2,value3",
                error_code = "ERR001",
                sis_user_id = new[] { errorUser },
                unique_id = new[] { errorUser }
            };

            var errors = new Errors.Errors
            {
                sis_import_errors = new[] { error },
                errors = new[] { error },
                message = "Error occurred"
            };

            // Act & Assert
            Assert.AreEqual(1, errors.sis_import_errors.Length);
            Assert.AreEqual(1, errors.errors.Length);
            Assert.AreEqual("Error occurred", errors.message);
            Assert.AreEqual("12345", errors.sis_import_errors[0].sis_import_id);
        }

        [TestMethod]
        public void Errors_Properties_DefaultInitialization()
        {
            // Arrange
            var errors = new Errors.Errors();

            // Act & Assert
            Assert.IsNull(errors.sis_import_errors);
            Assert.IsNull(errors.errors);
            Assert.IsNull(errors.message);
        }

    }
}
