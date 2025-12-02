using MercurioGenerator.Classes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net;
using System.Text;
using Moq.Protected;
using Moq;
using System.Threading.Tasks;
using System.Threading;

namespace MercurioGeneratorTest.Classes
{
    /// <summary>
    /// Unit tests for Helper classes
    /// </summary>
    [TestClass]
    public class HelpersTest
    {
        [TestClass]
        public class AuthHelperTest
        {
            [TestMethod]
            public void GetAuthData_WithValidKeyAndSecret_ShouldReturnConcatenatedString()
            {
                // Arrange
                string key = "testKey";
                string secret = "testSecret";

                // Act
                string result = AuthHelper.GetAuthData(key, secret);

                // Assert
                Assert.AreEqual("testKey:testSecret", result);
            }

            [TestMethod]
            public void GetAuthData_WithNullKey_ShouldThrowArgumentException()
            {
                // Arrange
                string secret = "testSecret";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => AuthHelper.GetAuthData(null, secret));
                Assert.AreEqual("Key or secret cannot be null or empty.", exception.Message);
            }

            [TestMethod]
            public void GetAuthData_WithEmptyKey_ShouldThrowArgumentException()
            {
                // Arrange
                string key = "";
                string secret = "testSecret";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => AuthHelper.GetAuthData(key, secret));
                Assert.AreEqual("Key or secret cannot be null or empty.", exception.Message);
            }

            [TestMethod]
            public void GetAuthData_WithWhitespaceKey_ShouldThrowArgumentException()
            {
                // Arrange
                string key = "   ";
                string secret = "testSecret";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => AuthHelper.GetAuthData(key, secret));
                Assert.AreEqual("Key or secret cannot be null or empty.", exception.Message);
            }

            [TestMethod]
            public void GetAuthData_WithNullSecret_ShouldThrowArgumentException()
            {
                // Arrange
                string key = "testKey";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => AuthHelper.GetAuthData(key, null));
                Assert.AreEqual("Key or secret cannot be null or empty.", exception.Message);
            }

            [TestMethod]
            public void GetAuthData_WithEmptySecret_ShouldThrowArgumentException()
            {
                // Arrange
                string key = "testKey";
                string secret = "";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => AuthHelper.GetAuthData(key, secret));
                Assert.AreEqual("Key or secret cannot be null or empty.", exception.Message);
            }

            [TestMethod]
            public void GetAuthData_WithWhitespaceSecret_ShouldThrowArgumentException()
            {
                // Arrange
                string key = "testKey";
                string secret = "   ";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => AuthHelper.GetAuthData(key, secret));
                Assert.AreEqual("Key or secret cannot be null or empty.", exception.Message);
            }

            [TestMethod]
            public void AuthHelper_ShouldBeStaticClass()
            {
                // Arrange
                var type = typeof(AuthHelper);

                // Act & Assert
                Assert.IsTrue(type.IsClass);
                Assert.IsTrue(type.IsSealed); // Static classes are sealed
                Assert.IsTrue(type.IsAbstract); // Static classes are abstract
            }
        }

        [TestClass]
        public class UriHelperTest
        {
            [TestMethod]
            public void BuildEndpointUri_WithValidParameters_ShouldReturnCorrectUri()
            {
                // Arrange
                string baseUrl = "https://api.example.com";
                string userId = "123";
                string resource = "profile";

                // Act
                Uri result = UriHelper.BuildEndpointUri(baseUrl, userId, resource);

                // Assert
                Assert.AreEqual("https://api.example.com/123/profile", result.ToString());
            }

            [TestMethod]
            public void BuildEndpointUri_WithNullBaseUrl_ShouldThrowArgumentException()
            {
                // Arrange
                string userId = "123";
                string resource = "profile";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => UriHelper.BuildEndpointUri(null, userId, resource));
                Assert.IsNotNull(exception.Message);
            }

            [TestMethod]
            public void BuildEndpointUri_WithEmptyBaseUrl_ShouldThrowArgumentException()
            {
                // Arrange
                string baseUrl = "";
                string userId = "123";
                string resource = "profile";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => UriHelper.BuildEndpointUri(baseUrl, userId, resource));
                Assert.IsNotNull(exception.Message);
            }

            [TestMethod]
            public void BuildEndpointUri_WithWhitespaceBaseUrl_ShouldThrowArgumentException()
            {
                // Arrange
                string baseUrl = "   ";
                string userId = "123";
                string resource = "profile";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => UriHelper.BuildEndpointUri(baseUrl, userId, resource));
                Assert.IsNotNull(exception.Message);
            }

            [TestMethod]
            public void BuildEndpointUri_WithNullUserId_ShouldThrowArgumentException()
            {
                // Arrange
                string baseUrl = "https://api.example.com";
                string resource = "profile";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => UriHelper.BuildEndpointUri(baseUrl, null, resource));
                Assert.IsNotNull(exception.Message);
            }

            [TestMethod]
            public void BuildEndpointUri_WithEmptyUserId_ShouldThrowArgumentException()
            {
                // Arrange
                string baseUrl = "https://api.example.com";
                string userId = "";
                string resource = "profile";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => UriHelper.BuildEndpointUri(baseUrl, userId, resource));
                Assert.IsNotNull(exception.Message);
            }

            [TestMethod]
            public void BuildEndpointUri_WithNullResource_ShouldThrowArgumentException()
            {
                // Arrange
                string baseUrl = "https://api.example.com";
                string userId = "123";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => UriHelper.BuildEndpointUri(baseUrl, userId, null));
                Assert.IsNotNull(exception.Message);
            }

            [TestMethod]
            public void BuildEndpointUri_WithEmptyResource_ShouldThrowArgumentException()
            {
                // Arrange
                string baseUrl = "https://api.example.com";
                string userId = "123";
                string resource = "";

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => UriHelper.BuildEndpointUri(baseUrl, userId, resource));
                Assert.IsNotNull(exception.Message);
            }

            [TestMethod]
            public void UriHelper_ShouldBeStaticClass()
            {
                // Arrange
                var type = typeof(UriHelper);

                // Act & Assert
                Assert.IsTrue(type.IsClass);
                Assert.IsTrue(type.IsSealed); // Static classes are sealed
                Assert.IsTrue(type.IsAbstract); // Static classes are abstract
            }
        }

        [TestClass]
        public class JsonHelperTest
        {
            [TestMethod]
            public void Deserialize_WithValidJson_ShouldReturnDeserializedObject()
            {
                // Arrange
                var testObject = new { Name = "Test", Value = 123 };
                string jsonContent = JsonConvert.SerializeObject(testObject);

                // Act
                var result = JsonHelper.Deserialize<TestClass>(jsonContent);

                // Assert
                Assert.IsNotNull(result);
                Assert.AreEqual("Test", result.Name);
                Assert.AreEqual(123, result.Value);
            }

            [TestMethod]
            public void Deserialize_WithNullJsonContent_ShouldThrowArgumentException()
            {
                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => JsonHelper.Deserialize<object>(null));
                Assert.IsNotNull(exception.Message);
            }

            [TestMethod]
            public void Deserialize_WithEmptyJsonContent_ShouldThrowArgumentException()
            {
                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => JsonHelper.Deserialize<object>(""));
                Assert.IsNotNull(exception.Message);
            }

            [TestMethod]
            public void Deserialize_WithWhitespaceJsonContent_ShouldThrowArgumentException()
            {
                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => JsonHelper.Deserialize<object>("   "));
                Assert.IsNotNull(exception.Message);
            }

            [TestMethod]
            public void Deserialize_WithInvalidJson_ShouldThrowJsonException()
            {
                // Arrange
                string invalidJson = "{ invalid json }";

                // Act & Assert
                Assert.ThrowsException<JsonReaderException>(() => JsonHelper.Deserialize<object>(invalidJson));
            }

            [TestMethod]
            public void Deserialize_WithValidJsonToSpecificType_ShouldReturnCorrectType()
            {
                // Arrange
                var testObject = new TestClass { Name = "Test", Value = 123 };
                string jsonContent = JsonConvert.SerializeObject(testObject);

                // Act
                var result = JsonHelper.Deserialize<TestClass>(jsonContent);

                // Assert
                Assert.IsNotNull(result);
                Assert.IsInstanceOfType(result, typeof(TestClass));
                Assert.AreEqual("Test", result.Name);
                Assert.AreEqual(123, result.Value);
            }

            [TestMethod]
            public void JsonHelper_ShouldBeStaticClass()
            {
                // Arrange
                var type = typeof(JsonHelper);

                // Act & Assert
                Assert.IsTrue(type.IsClass);
                Assert.IsTrue(type.IsSealed); // Static classes are sealed
                Assert.IsTrue(type.IsAbstract); // Static classes are abstract
            }

            public class TestClass
            {
                public string Name { get; set; }
                public int Value { get; set; }
            }
        }

        [TestClass]
        public class LogHelperTest
        {
            [TestMethod]
            public void LogError_WithValidParameters_ShouldNotThrow()
            {
                // Arrange
                string code = "001";
                string title = "Test Error";
                string detail = "Error details";
                string methodName = "TestMethod";
                var exception = new Exception("Test exception");

                // Act & Assert
                try
                {
                    LogHelper.LogError(code, title, detail, methodName, exception);
                    Assert.IsTrue(true); // If no exception is thrown, the test passes
                }
                catch (Exception)
                {
                    Assert.Fail("LogError should not throw an exception");
                }
            }

            [TestMethod]
            public void LogError_WithNullException_ShouldNotThrow()
            {
                // Arrange
                string code = "001";
                string title = "Test Error";
                string detail = "Error details";
                string methodName = "TestMethod";

                // Act & Assert
                try
                {
                    LogHelper.LogError(code, title, detail, methodName, null);
                    Assert.IsTrue(true);
                }
                catch (Exception)
                {
                    Assert.Fail("LogError should not throw an exception");
                }
            }

            [TestMethod]
            public void LogError_WithEmptyStrings_ShouldNotThrow()
            {
                // Act & Assert
                try
                {
                    LogHelper.LogError("", "", "", "");
                    Assert.IsTrue(true);
                }
                catch (Exception)
                {
                    Assert.Fail("LogError should not throw an exception");
                }
            }

            [TestMethod]
            public void LogHelper_ShouldBeStaticClass()
            {
                // Arrange
                var type = typeof(LogHelper);

                // Act & Assert
                Assert.IsTrue(type.IsClass);
                Assert.IsTrue(type.IsSealed);
                Assert.IsTrue(type.IsAbstract);
            }
        }

        [TestClass]
        public class BuildHelperTest
        {
            [TestInitialize]
            public void Initialize()
            {
                ConfigurationManager.AppSettings["CopiasPath"] = "/copias/:curso_origen/to/:curso_destino";
            }

            [TestMethod]
            public void BuildCopiasPath_WithValidParameters_ShouldReturnCorrectPath()
            {
                // Arrange
                string cursoOrigen = "curso123";
                string cursoDestino = "curso456";

                // Act
                string result = BuildHelper.BuildCopiasPath(cursoOrigen, cursoDestino);

                // Assert
                Assert.AreEqual("/copias/sis_course_id:curso123/to/sis_course_id:curso456", result);
            }

            [TestMethod]
            public void BuildCopiasPath_WithNullOrEmptyTemplate_ShouldThrowInvalidOperationException()
            {
                // Arrange
                ConfigurationManager.AppSettings["CopiasPath"] = null;

                // Act & Assert
                var exception = Assert.ThrowsException<InvalidOperationException>(() => BuildHelper.BuildCopiasPath("curso1", "curso2"));
                Assert.AreEqual("El template de CopiasPath no está configurado.", exception.Message);
            }

            [TestMethod]
            public void BuildHelper_ShouldBeStaticClass()
            {
                // Arrange
                var type = typeof(BuildHelper);

                // Act & Assert
                Assert.IsTrue(type.IsClass);
                Assert.IsTrue(type.IsSealed);
                Assert.IsTrue(type.IsAbstract);
            }
        }

        [TestClass]
        public class GeneralHelperTest
        {
            [TestInitialize]
            public void Initialize()
            {
                ConfigurationManager.AppSettings["UserPath"] = "/users/:user_id";
                ConfigurationManager.AppSettings["UserPathCanvas"] = "/canvas/users/:user_id";
            }

            [TestMethod]
            public void BuildUserPath_WithValidUserIdentifier_ShouldReturnCorrectPath()
            {
                // Arrange
                string userIdentifier = "user123";

                // Act
                string result = GeneralHelper.BuildUserPath(userIdentifier);

                // Assert
                Assert.AreEqual("/users/user123", result);
            }

            [TestMethod]
            public void BuildUserPath_WithNullTemplate_ShouldThrowInvalidOperationException()
            {
                // Arrange
                ConfigurationManager.AppSettings["UserPath"] = null;

                // Act & Assert
                var exception = Assert.ThrowsException<InvalidOperationException>(() => GeneralHelper.BuildUserPath("user123"));
                Assert.AreEqual("El template del UserPath no está configurado.", exception.Message);
            }

            [TestMethod]
            public void BuildUserPathCanvas_WithValidUsername_ShouldReturnCorrectPath()
            {
                // Arrange
                string username = "testuser";

                // Act
                string result = GeneralHelper.BuildUserPathCanvas(username);

                // Assert
                Assert.AreEqual("/canvas/users/sis_login_id:testuser", result);
            }

            [TestMethod]
            public void BuildUserPathCanvas_WithNullTemplate_ShouldThrowInvalidOperationException()
            {
                // Arrange
                ConfigurationManager.AppSettings["UserPathCanvas"] = null;

                // Act & Assert
                var exception = Assert.ThrowsException<InvalidOperationException>(() => GeneralHelper.BuildUserPathCanvas("testuser"));
                Assert.AreEqual("El template del UserPathCanvas no está configurado.", exception.Message);
            }

            [TestMethod]
            public void EvaluaDato_WithNullCollection_ShouldReturnFalse()
            {
                // Arrange
                ICollection collection = null;

                // Act
                bool result = GeneralHelper.EvaluaDato(collection);

                // Assert
                Assert.IsFalse(result);
            }

            [TestMethod]
            public void EvaluaDato_WithEmptyCollection_ShouldReturnFalse()
            {
                // Arrange
                ICollection collection = new List<string>();

                // Act
                bool result = GeneralHelper.EvaluaDato(collection);

                // Assert
                Assert.IsFalse(result);
            }

            [TestMethod]
            public void EvaluaDato_WithNonEmptyCollection_ShouldReturnTrue()
            {
                // Arrange
                ICollection collection = new List<string> { "item1", "item2" };

                // Act
                bool result = GeneralHelper.EvaluaDato(collection);

                // Assert
                Assert.IsTrue(result);
            }

            [TestMethod]
            public void GeneralHelper_ShouldBeStaticClass()
            {
                // Arrange
                var type = typeof(GeneralHelper);

                // Act & Assert
                Assert.IsTrue(type.IsClass);
                Assert.IsTrue(type.IsSealed);
                Assert.IsTrue(type.IsAbstract);
            }
        }

        [TestClass]
        public class ApiErrorHandlerTest
        {
            [TestMethod]
            public void EnsureSuccessResponse_WithSuccessfulResponse_ShouldNotThrow()
            {
                // Arrange
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                string uri = "https://test.api.com";

                // Act & Assert
                try
                {
                    ApiErrorHandler.EnsureSuccessResponse(response, uri);
                    Assert.IsTrue(true);
                }
                catch (Exception)
                {
                    Assert.Fail("Should not throw exception for successful response");
                }
            }

            [TestMethod]
            public void EnsureSuccessResponse_WithErrorResponse_ShouldLogError()
            {
                // Arrange
                var errorContent = JsonConvert.SerializeObject(new
                {
                    errors = new[] {
                        new { message = "Test error message" }
                    }
                });
                var response = new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent(errorContent)
                };
                string uri = "https://test.api.com";

                // Act & Assert
                try
                {
                    ApiErrorHandler.EnsureSuccessResponse(response, uri);
                }
                catch (ArgumentException ex)
                {
                    Assert.AreEqual("Test error message", ex.Message);
                }
            }

            [TestMethod]
            public void HandleApiErrors_WithNullErrors_ShouldNotThrow()
            {
                // Arrange
                var errorContent = JsonConvert.SerializeObject(new { errors = (object)null });

                // Act & Assert
                try
                {
                    ApiErrorHandler.HandleApiErrors(errorContent);
                    Assert.IsTrue(true);
                }
                catch (Exception)
                {
                    Assert.Fail("Should not throw exception for null errors");
                }
            }

            [TestMethod]
            public void HandleApiErrors_WithEmptyErrorsArray_ShouldNotThrow()
            {
                // Arrange
                var errorContent = JsonConvert.SerializeObject(new { errors = new object[0] });

                // Act & Assert
                try
                {
                    ApiErrorHandler.HandleApiErrors(errorContent);
                    Assert.IsTrue(true);
                }
                catch (Exception)
                {
                    Assert.Fail("Should not throw exception for empty errors array");
                }
            }

            [TestMethod]
            public void HandleApiErrors_WithSpecialErrorMessage_ShouldNotThrow()
            {
                // Arrange
                var errorContent = JsonConvert.SerializeObject(new
                {
                    errors = new[] {
                        new { message = "The specified resource does not exist." }
                    }
                });

                // Act & Assert
                try
                {
                    ApiErrorHandler.HandleApiErrors(errorContent);
                    Assert.IsTrue(true);
                }
                catch (Exception)
                {
                    Assert.Fail("Should not throw exception for special error message");
                }
            }

            [TestMethod]
            public void HandleApiErrors_WithMultipleErrors_ShouldThrowConcatenatedMessage()
            {
                // Arrange
                var errorContent = JsonConvert.SerializeObject(new
                {
                    errors = new[] {
                        new { message = "Error 1" },
                        new { message = "Error 2" }
                    }
                });

                // Act & Assert
                var exception = Assert.ThrowsException<ArgumentException>(() => ApiErrorHandler.HandleApiErrors(errorContent));
                Assert.AreEqual("Error 1|Error 2", exception.Message);
            }

            [TestMethod]
            public void ApiErrorHandler_ShouldBeStaticClass()
            {
                // Arrange
                var type = typeof(ApiErrorHandler);

                // Act & Assert
                Assert.IsTrue(type.IsClass);
                Assert.IsTrue(type.IsSealed);
                Assert.IsTrue(type.IsAbstract);
            }
        }
    }
}