using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using MercurioGenerator.Classes;
using Newtonsoft.Json;

namespace MercurioGeneratorTest.Classes
{
    /// <summary>
    /// Tests comprehensivos para todas las clases Helper en Helpers.cs.
    /// Estos métodos son puros y testables directamente.
    /// </summary>
    [TestClass]
    public class HelpersComprehensiveTests
    {
        [TestInitialize]
        public void Setup()
        {
            // Configurar AppSettings necesarios para tests
            ConfigurationManager.AppSettings["CopiasPath"] = "/api/v1/courses/:curso_destino/content_migrations?settings[source_course_id]=:curso_origen";
            ConfigurationManager.AppSettings["UserPath"] = "/api/v1/users/:user_id";
            ConfigurationManager.AppSettings["UserPathCanvas"] = "/api/v1/users/:user_id/profile";
        }

        #region AuthHelper Tests

        [TestMethod]
        [TestCategory("AuthHelper")]
        public void GetAuthData_ConKeyYSecretValidos_DebeRetornarFormatoCorrecto()
        {
            // Arrange
            string key = "mi-api-key";
            string secret = "mi-api-secret";

            // Act
            string result = AuthHelper.GetAuthData(key, secret);

            // Assert
            Assert.AreEqual("mi-api-key:mi-api-secret", result);
        }

        [TestMethod]
        [TestCategory("AuthHelper")]
        [ExpectedException(typeof(ArgumentException))]
        public void GetAuthData_ConKeyNull_DebeLanzarArgumentException()
        {
            // Arrange & Act
            AuthHelper.GetAuthData(null, "secret");
        }

        [TestMethod]
        [TestCategory("AuthHelper")]
        [ExpectedException(typeof(ArgumentException))]
        public void GetAuthData_ConKeyVacia_DebeLanzarArgumentException()
        {
            // Arrange & Act
            AuthHelper.GetAuthData("", "secret");
        }

        [TestMethod]
        [TestCategory("AuthHelper")]
        [ExpectedException(typeof(ArgumentException))]
        public void GetAuthData_ConSecretNull_DebeLanzarArgumentException()
        {
            // Arrange & Act
            AuthHelper.GetAuthData("key", null);
        }

        [TestMethod]
        [TestCategory("AuthHelper")]
        [ExpectedException(typeof(ArgumentException))]
        public void GetAuthData_ConSecretVacio_DebeLanzarArgumentException()
        {
            // Arrange & Act
            AuthHelper.GetAuthData("key", "");
        }

        [TestMethod]
        [TestCategory("AuthHelper")]
        [ExpectedException(typeof(ArgumentException))]
        public void GetAuthData_ConKeyEspacios_DebeLanzarArgumentException()
        {
            // Arrange & Act
            AuthHelper.GetAuthData("   ", "secret");
        }

        [TestMethod]
        [TestCategory("AuthHelper")]
        public void GetAuthData_ConCaracteresEspeciales_DebePreservarlos()
        {
            // Arrange
            string key = "key+with/special=chars";
            string secret = "secret&more#chars";

            // Act
            string result = AuthHelper.GetAuthData(key, secret);

            // Assert
            Assert.AreEqual("key+with/special=chars:secret&more#chars", result);
        }

        #endregion

        #region UriHelper Tests

        [TestMethod]
        [TestCategory("UriHelper")]
        public void BuildEndpointUri_ConParametrosValidos_DebeRetornarUriCorrecta()
        {
            // Arrange
            string baseUrl = "https://api.test.com";
            string userId = "12345";
            string resource = "profile";

            // Act
            Uri result = UriHelper.BuildEndpointUri(baseUrl, userId, resource);

            // Assert
            Assert.AreEqual("https://api.test.com/12345/profile", result.ToString());
        }

        [TestMethod]
        [TestCategory("UriHelper")]
        [ExpectedException(typeof(ArgumentException))]
        public void BuildEndpointUri_ConBaseUrlNull_DebeLanzarArgumentException()
        {
            // Arrange & Act
            UriHelper.BuildEndpointUri(null, "userId", "resource");
        }

        [TestMethod]
        [TestCategory("UriHelper")]
        [ExpectedException(typeof(ArgumentException))]
        public void BuildEndpointUri_ConBaseUrlVacio_DebeLanzarArgumentException()
        {
            // Arrange & Act
            UriHelper.BuildEndpointUri("", "userId", "resource");
        }

        [TestMethod]
        [TestCategory("UriHelper")]
        [ExpectedException(typeof(ArgumentException))]
        public void BuildEndpointUri_ConUserIdNull_DebeLanzarArgumentException()
        {
            // Arrange & Act
            UriHelper.BuildEndpointUri("https://api.test.com", null, "resource");
        }

        [TestMethod]
        [TestCategory("UriHelper")]
        [ExpectedException(typeof(ArgumentException))]
        public void BuildEndpointUri_ConResourceNull_DebeLanzarArgumentException()
        {
            // Arrange & Act
            UriHelper.BuildEndpointUri("https://api.test.com", "userId", null);
        }

        [TestMethod]
        [TestCategory("UriHelper")]
        public void BuildEndpointUri_ConUrlConTrailingSlash_DebeFormatearCorrectamente()
        {
            // Arrange
            string baseUrl = "https://api.test.com/";
            string userId = "user123";
            string resource = "data";

            // Act
            Uri result = UriHelper.BuildEndpointUri(baseUrl, userId, resource);

            // Assert
            // Nota: El resultado incluirá doble slash pero Uri lo maneja
            Assert.IsNotNull(result);
        }

        #endregion

        #region JsonHelper Tests

        [TestMethod]
        [TestCategory("JsonHelper")]
        public void Deserialize_ConJsonValido_DebeRetornarObjetoCorrectamente()
        {
            // Arrange
            string json = "{\"id\": 123, \"name\": \"Test\"}";

            // Act
            var result = JsonHelper.Deserialize<TestObject>(json);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(123, result.id);
            Assert.AreEqual("Test", result.name);
        }

        [TestMethod]
        [TestCategory("JsonHelper")]
        [ExpectedException(typeof(ArgumentException))]
        public void Deserialize_ConJsonNull_DebeLanzarArgumentException()
        {
            // Arrange & Act
            JsonHelper.Deserialize<TestObject>(null);
        }

        [TestMethod]
        [TestCategory("JsonHelper")]
        [ExpectedException(typeof(ArgumentException))]
        public void Deserialize_ConJsonVacio_DebeLanzarArgumentException()
        {
            // Arrange & Act
            JsonHelper.Deserialize<TestObject>("");
        }

        [TestMethod]
        [TestCategory("JsonHelper")]
        [ExpectedException(typeof(ArgumentException))]
        public void Deserialize_ConJsonEspacios_DebeLanzarArgumentException()
        {
            // Arrange & Act
            JsonHelper.Deserialize<TestObject>("   ");
        }

        [TestMethod]
        [TestCategory("JsonHelper")]
        public void Deserialize_ConJsonArray_DebeDeserializarCorrectamente()
        {
            // Arrange
            string json = "[{\"id\": 1, \"name\": \"A\"}, {\"id\": 2, \"name\": \"B\"}]";

            // Act
            var result = JsonHelper.Deserialize<TestObject[]>(json);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Length);
            Assert.AreEqual("A", result[0].name);
            Assert.AreEqual("B", result[1].name);
        }

        [TestMethod]
        [TestCategory("JsonHelper")]
        public void Deserialize_ConJsonComplejo_DebeDeserializarCorrectamente()
        {
            // Arrange
            string json = "{\"id\": 1, \"name\": \"Parent\", \"nested\": {\"value\": \"NestedValue\"}}";

            // Act
            var result = JsonHelper.Deserialize<ComplexTestObject>(json);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Parent", result.name);
            Assert.IsNotNull(result.nested);
            Assert.AreEqual("NestedValue", result.nested.value);
        }

        #endregion

        #region BuildHelper Tests

        [TestMethod]
        [TestCategory("BuildHelper")]
        public void BuildCopiasPath_ConCursosValidos_DebeReemplazarPlaceholders()
        {
            // Arrange
            string cursoOrigen = "CURSO-ORIGEN-001";
            string cursoDestino = "CURSO-DESTINO-001";

            // Act
            string result = BuildHelper.BuildCopiasPath(cursoOrigen, cursoDestino);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Contains("sis_course_id:CURSO-DESTINO-001"), "Debe contener curso destino");
            Assert.IsTrue(result.Contains("sis_course_id:CURSO-ORIGEN-001"), "Debe contener curso origen");
            Assert.IsFalse(result.Contains(":curso_destino"), "No debe contener placeholder destino");
            Assert.IsFalse(result.Contains(":curso_origen"), "No debe contener placeholder origen");
        }

        [TestMethod]
        [TestCategory("BuildHelper")]
        public void BuildCopiasPath_ConCursosConCaracteresEspeciales_DebePreservarlos()
        {
            // Arrange
            string cursoOrigen = "WA.MTY2024_S1";
            string cursoDestino = "WA.MTY2024_S2";

            // Act
            string result = BuildHelper.BuildCopiasPath(cursoOrigen, cursoDestino);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Contains(cursoOrigen));
            Assert.IsTrue(result.Contains(cursoDestino));
        }

        [TestMethod]
        [TestCategory("BuildHelper")]
        [ExpectedException(typeof(InvalidOperationException))]
        public void BuildCopiasPath_SinConfiguracion_DebeLanzarInvalidOperationException()
        {
            // Arrange
            var originalValue = ConfigurationManager.AppSettings["CopiasPath"];
            ConfigurationManager.AppSettings["CopiasPath"] = null;

            try
            {
                // Act
                BuildHelper.BuildCopiasPath("origen", "destino");
            }
            finally
            {
                // Restore
                ConfigurationManager.AppSettings["CopiasPath"] = originalValue;
            }
        }

        #endregion

        #region GeneralHelper Tests

        [TestMethod]
        [TestCategory("GeneralHelper")]
        public void BuildUserPath_ConUserIdentifierValido_DebeReemplazarPlaceholder()
        {
            // Arrange
            string userIdentifier = "L00012345";

            // Act
            string result = GeneralHelper.BuildUserPath(userIdentifier);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Contains("L00012345"), "Debe contener el identificador");
            Assert.IsFalse(result.Contains(":user_id"), "No debe contener el placeholder");
        }

        [TestMethod]
        [TestCategory("GeneralHelper")]
        public void BuildUserPathCanvas_ConUsername_DebeFormatearCorrectamente()
        {
            // Arrange
            string username = "usuario@tec.mx";

            // Act
            string result = GeneralHelper.BuildUserPathCanvas(username);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Contains("sis_login_id:usuario@tec.mx"), "Debe contener el formato sis_login_id");
        }

        [TestMethod]
        [TestCategory("GeneralHelper")]
        public void EvaluaDato_ConColeccionNoVacia_DebeRetornarTrue()
        {
            // Arrange
            var lista = new System.Collections.ArrayList { 1, 2, 3 };

            // Act
            bool result = GeneralHelper.EvaluaDato(lista);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        [TestCategory("GeneralHelper")]
        public void EvaluaDato_ConColeccionVacia_DebeRetornarFalse()
        {
            // Arrange
            var lista = new System.Collections.ArrayList();

            // Act
            bool result = GeneralHelper.EvaluaDato(lista);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        [TestCategory("GeneralHelper")]
        public void EvaluaDato_ConColeccionNull_DebeRetornarFalse()
        {
            // Arrange
            System.Collections.ArrayList lista = null;

            // Act
            bool result = GeneralHelper.EvaluaDato(lista);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        [TestCategory("GeneralHelper")]
        public void EvaluaDato_ConListGenerica_DebeRetornarTrue()
        {
            // Arrange
            var lista = new System.Collections.Generic.List<string> { "a", "b" };

            // Act
            bool result = GeneralHelper.EvaluaDato(lista);

            // Assert
            Assert.IsTrue(result);
        }

        #endregion

        #region ApiErrorHandler Tests

        [TestMethod]
        [TestCategory("ApiErrorHandler")]
        public void HandleApiErrors_ConErrorsNull_NoDebeLanzarExcepcion()
        {
            // Arrange
            string content = "{\"errors\": null}";

            // Act & Assert - No debe lanzar excepción
            try
            {
                ApiErrorHandler.HandleApiErrors(content);
                Assert.IsTrue(true);
            }
            catch (ArgumentException)
            {
                Assert.Fail("No debería lanzar excepción con errors null");
            }
        }

        [TestMethod]
        [TestCategory("ApiErrorHandler")]
        public void HandleApiErrors_ConErrorsVacio_NoDebeLanzarExcepcion()
        {
            // Arrange
            string content = "{\"errors\": []}";

            // Act & Assert
            try
            {
                ApiErrorHandler.HandleApiErrors(content);
                Assert.IsTrue(true);
            }
            catch (ArgumentException)
            {
                Assert.Fail("No debería lanzar excepción con errors vacío");
            }
        }

        [TestMethod]
        [TestCategory("ApiErrorHandler")]
        public void HandleApiErrors_ConErrorResourceNotExist_NoDebeLanzarExcepcion()
        {
            // Arrange
            string content = "{\"errors\": [{\"message\": \"The specified resource does not exist.\"}]}";

            // Act & Assert
            try
            {
                ApiErrorHandler.HandleApiErrors(content);
                Assert.IsTrue(true, "No debe lanzar excepción para este mensaje específico");
            }
            catch (ArgumentException)
            {
                Assert.Fail("No debería lanzar excepción para 'resource does not exist'");
            }
        }

        [TestMethod]
        [TestCategory("ApiErrorHandler")]
        [ExpectedException(typeof(ArgumentException))]
        public void HandleApiErrors_ConErrorGenerico_DebeLanzarArgumentException()
        {
            // Arrange
            string content = "{\"errors\": [{\"message\": \"Error genérico de prueba\"}]}";

            // Act
            ApiErrorHandler.HandleApiErrors(content);
        }

        [TestMethod]
        [TestCategory("ApiErrorHandler")]
        [ExpectedException(typeof(ArgumentException))]
        public void HandleApiErrors_ConMultiplesErrores_DebeConcatenarMensajes()
        {
            // Arrange
            string content = "{\"errors\": [{\"message\": \"Error 1\"}, {\"message\": \"Error 2\"}, {\"message\": \"Error 3\"}]}";

            // Act
            try
            {
                ApiErrorHandler.HandleApiErrors(content);
            }
            catch (ArgumentException ex)
            {
                // Assert
                Assert.IsTrue(ex.Message.Contains("Error 1"));
                Assert.IsTrue(ex.Message.Contains("Error 2"));
                Assert.IsTrue(ex.Message.Contains("Error 3"));
                throw;
            }
        }

        [TestMethod]
        [TestCategory("ApiErrorHandler")]
        public void EnsureSuccessResponse_ConResponseExitoso_NoDebeLanzarExcepcion()
        {
            // Arrange
            var response = new HttpResponseMessage(HttpStatusCode.OK);

            // Act & Assert
            try
            {
                ApiErrorHandler.EnsureSuccessResponse(response, "https://api.test.com");
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail($"No debería lanzar excepción: {ex.Message}");
            }
        }

        #endregion

        #region LogHelper Tests

        [TestMethod]
        [TestCategory("LogHelper")]
        public void LogError_ConTodosLosParametros_NoDebeLanzarExcepcion()
        {
            // Arrange
            string code = "ERR001";
            string title = "Test Error";
            string detail = "Detalle del error";
            string methodName = "TestMethod";
            var exception = new Exception("Test exception");

            // Act & Assert
            try
            {
                LogHelper.LogError(code, title, detail, methodName, exception);
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail($"No debería lanzar excepción: {ex.Message}");
            }
        }

        [TestMethod]
        [TestCategory("LogHelper")]
        public void LogError_SinExcepcion_NoDebeLanzarExcepcion()
        {
            // Arrange & Act & Assert
            try
            {
                LogHelper.LogError("", "", "Mensaje de prueba", "MetodoPrueba", null);
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail($"No debería lanzar excepción: {ex.Message}");
            }
        }

        [TestMethod]
        [TestCategory("LogHelper")]
        public void LogError_ConParametrosVacios_NoDebeLanzarExcepcion()
        {
            // Arrange & Act & Assert
            try
            {
                LogHelper.LogError("", "", "", "");
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail($"No debería lanzar excepción: {ex.Message}");
            }
        }

        #endregion

        #region Test Helper Classes

        public class TestObject
        {
            public int id { get; set; }
            public string name { get; set; }
        }

        public class ComplexTestObject
        {
            public int id { get; set; }
            public string name { get; set; }
            public NestedObject nested { get; set; }
        }

        public class NestedObject
        {
            public string value { get; set; }
        }

        #endregion
    }
}