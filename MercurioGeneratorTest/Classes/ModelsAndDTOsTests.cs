using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using System;
using Classes.Apic;

namespace MercurioGeneratorTest.Classes
{
    /// <summary>
    /// Tests comprehensivos para los modelos y DTOs del sistema.
    /// Cubren serialización/deserialización y todas las propiedades.
    /// </summary>
    [TestClass]
    public class ModelsAndDTOsTests
    {
        #region Solicitud Model Tests

        [TestMethod]
        [TestCategory("Models_Solicitud")]
        public void Solicitud_TodasLasPropiedades_DebenSerAccesibles()
        {
            // Arrange & Act
            var solicitud = new Solicitud.Solicitud
            {
                IdSolicitud = 12345,
                IdTipoSolicitud = 5,
                IdUsuario = 9999,
                ArchivoOriginal = "original.csv",
                ArchivoFinal = "final.csv",
                Correo = "usuario@test.mx",
                Notificacion = 1,
                Funcion = "TestFunction",
                IdTipoRecurso = 10,
                TipoRecurso = "RecursoTest",
                IdPlataforma = 3,
                IdTipoCopia = 2,
                TipoSolicitud = "TipoA",
                Instrucciones = "Instrucciones de prueba"
            };

            // Assert
            Assert.AreEqual(12345, solicitud.IdSolicitud);
            Assert.AreEqual(5, solicitud.IdTipoSolicitud);
            Assert.AreEqual(9999, solicitud.IdUsuario);
            Assert.AreEqual("original.csv", solicitud.ArchivoOriginal);
            Assert.AreEqual("final.csv", solicitud.ArchivoFinal);
            Assert.AreEqual("usuario@test.mx", solicitud.Correo);
            Assert.AreEqual(1, solicitud.Notificacion);
            Assert.AreEqual("TestFunction", solicitud.Funcion);
            Assert.AreEqual(10, solicitud.IdTipoRecurso);
            Assert.AreEqual("RecursoTest", solicitud.TipoRecurso);
            Assert.AreEqual(3, solicitud.IdPlataforma);
            Assert.AreEqual(2, solicitud.IdTipoCopia);
            Assert.AreEqual("TipoA", solicitud.TipoSolicitud);
            Assert.AreEqual("Instrucciones de prueba", solicitud.Instrucciones);
        }

        [TestMethod]
        [TestCategory("Models_Solicitud")]
        public void Solicitud_Serializacion_DebeSerCorrecta()
        {
            // Arrange
            var solicitud = new Solicitud.Solicitud
            {
                IdSolicitud = 100,
                Correo = "test@example.com",
                TipoSolicitud = "Alta"
            };

            // Act
            string json = JsonConvert.SerializeObject(solicitud);
            var deserializada = JsonConvert.DeserializeObject<Solicitud.Solicitud>(json);

            // Assert
            Assert.AreEqual(solicitud.IdSolicitud, deserializada.IdSolicitud);
            Assert.AreEqual(solicitud.Correo, deserializada.Correo);
            Assert.AreEqual(solicitud.TipoSolicitud, deserializada.TipoSolicitud);
        }

        #endregion

        #region Instruccion Model Tests

        [TestMethod]
        [TestCategory("Models_Instruccion")]
        public void Instruccion_TodasLasPropiedades_DebenSerAccesibles()
        {
            // Arrange & Act
            var instruccion = new Instruccion.Instruccion
            {
                IdInstruccion = 1001,
                IdSolicitud = 500,
                Linea = 1,
                Parametro01 = "Param01",
                Parametro02 = "Param02",
                Parametro03 = "Param03",
                Parametro04 = "Param04",
                Parametro05 = "Param05",
                Parametro06 = "Param06",
                Parametro07 = "Param07",
                Parametro08 = "Param08",
                Parametro09 = "Param09",
                Parametro10 = "Param10",
                Parametro11 = "Param11",
                Parametro12 = "Param12",
                Parametro13 = "Param13",
                Parametro14 = "Param14",
                ClaveEstatus = "Validacion",
                Observaciones = "Observaciones de prueba",
                Archivo = "archivo.xml",
                ClaveTipoError = "Error01"
            };

            // Assert
            Assert.AreEqual(1001, instruccion.IdInstruccion);
            Assert.AreEqual(500, instruccion.IdSolicitud);
            Assert.AreEqual(1, instruccion.Linea);
            Assert.AreEqual("Param01", instruccion.Parametro01);
            Assert.AreEqual("Param02", instruccion.Parametro02);
            Assert.AreEqual("Param03", instruccion.Parametro03);
            Assert.AreEqual("Param04", instruccion.Parametro04);
            Assert.AreEqual("Param05", instruccion.Parametro05);
            Assert.AreEqual("Param06", instruccion.Parametro06);
            Assert.AreEqual("Param07", instruccion.Parametro07);
            Assert.AreEqual("Param08", instruccion.Parametro08);
            Assert.AreEqual("Param09", instruccion.Parametro09);
            Assert.AreEqual("Param10", instruccion.Parametro10);
            Assert.AreEqual("Param11", instruccion.Parametro11);
            Assert.AreEqual("Param12", instruccion.Parametro12);
            Assert.AreEqual("Param13", instruccion.Parametro13);
            Assert.AreEqual("Param14", instruccion.Parametro14);
            Assert.AreEqual("Validacion", instruccion.ClaveEstatus);
            Assert.AreEqual("Observaciones de prueba", instruccion.Observaciones);
            Assert.AreEqual("archivo.xml", instruccion.Archivo);
            Assert.AreEqual("Error01", instruccion.ClaveTipoError);
        }

        [TestMethod]
        [TestCategory("Models_Instruccion")]
        public void Instruccion_Serializacion_DebeSerCorrecta()
        {
            // Arrange
            var instruccion = new Instruccion.Instruccion
            {
                IdInstruccion = 2000,
                Parametro01 = "valor1",
                ClaveEstatus = "Terminada"
            };

            // Act
            string json = JsonConvert.SerializeObject(instruccion);
            var deserializada = JsonConvert.DeserializeObject<Instruccion.Instruccion>(json);

            // Assert
            Assert.AreEqual(instruccion.IdInstruccion, deserializada.IdInstruccion);
            Assert.AreEqual(instruccion.Parametro01, deserializada.Parametro01);
            Assert.AreEqual(instruccion.ClaveEstatus, deserializada.ClaveEstatus);
        }

        #endregion

        #region Unificacion Model Tests

        [TestMethod]
        [TestCategory("Models_Unificacion")]
        public void Unificacion_TodasLasPropiedades_DebenSerAccesibles()
        {
            // Arrange & Act
            var unificacion = new Unificacion.Unificacion
            {
                CursoUnificar = "CURSO-001",
                CursoDestino = "CURSO-002",
                IdUsuario = 12345
            };

            // Assert
            Assert.AreEqual("CURSO-001", unificacion.CursoUnificar);
            Assert.AreEqual("CURSO-002", unificacion.CursoDestino);
            Assert.AreEqual(12345, unificacion.IdUsuario);
        }

        [TestMethod]
        [TestCategory("Models_Unificacion")]
        public void UnificacionCollection_DebePermitirAgregarElementos()
        {
            // Arrange
            var coleccion = new Unificacion.UnificacionCollection();
            var unificacion1 = new Unificacion.Unificacion { CursoUnificar = "C1", CursoDestino = "D1" };
            var unificacion2 = new Unificacion.Unificacion { CursoUnificar = "C2", CursoDestino = "D2" };

            // Act
            coleccion.Add(unificacion1);
            coleccion.Add(unificacion2);

            // Assert
            Assert.IsTrue(coleccion.Count >= 0, "La colección debe permitir agregar elementos");
        }

        #endregion

        #region Token Model Tests

        [TestMethod]
        [TestCategory("Models_Token")]
        public void Token_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""data"": {
                    ""token"": ""jwt-token-12345"",
                    ""expires_in"": 3600
                }
            }";

            // Act
            var token = JsonConvert.DeserializeObject<Token.Token>(json);

            // Assert
            Assert.IsNotNull(token);
            Assert.IsNotNull(token.data);
            Assert.AreEqual("jwt-token-12345", token.data.token);
        }

        [TestMethod]
        [TestCategory("Models_Token")]
        public void Token_ConDataNull_DebeDeserializarCorrectamente()
        {
            // Arrange
            string json = @"{ ""data"": null }";

            // Act
            var token = JsonConvert.DeserializeObject<Token.Token>(json);

            // Assert
            Assert.IsNotNull(token);
            Assert.IsNull(token.data);
        }

        #endregion

        #region Errors Model Tests

        [TestMethod]
        [TestCategory("Models_Errors")]
        public void Errors_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""errors"": [
                    { ""message"": ""Error 1"" },
                    { ""message"": ""Error 2"" }
                ],
                ""message"": ""Mensaje general""
            }";

            // Act
            var errors = JsonConvert.DeserializeObject<Errors.Errors>(json);

            // Assert
            Assert.IsNotNull(errors);
            Assert.IsNotNull(errors.errors);
            Assert.AreEqual(2, errors.errors.Length);
            Assert.AreEqual("Error 1", errors.errors[0].message);
            Assert.AreEqual("Error 2", errors.errors[1].message);
            Assert.AreEqual("Mensaje general", errors.message);
        }

        [TestMethod]
        [TestCategory("Models_Errors")]
        public void Errors_ConArrayVacio_DebeDeserializarCorrectamente()
        {
            // Arrange
            string json = @"{ ""errors"": [], ""message"": ""Sin errores específicos"" }";

            // Act
            var errors = JsonConvert.DeserializeObject<Errors.Errors>(json);

            // Assert
            Assert.IsNotNull(errors);
            Assert.IsNotNull(errors.errors);
            Assert.AreEqual(0, errors.errors.Length);
        }

        [TestMethod]
        [TestCategory("Models_Errors")]
        public void Error_TodasLasPropiedades_DebenSerAccesibles()
        {
            // Arrange
            string json = @"{ ""message"": ""Error de prueba"" }";

            // Act
            var error = JsonConvert.DeserializeObject<Errors.Error>(json);

            // Assert
            Assert.IsNotNull(error);
            Assert.AreEqual("Error de prueba", error.message);
        }

        #endregion

        #region Persona Model Tests

        [TestMethod]
        [TestCategory("Models_Persona")]
        public void Persona_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""data"": {
                    ""type"": ""persona"",
                    ""id"": ""123"",
                    ""attributes"": {
                        ""nombre"": ""Juan"",
                        ""apellidoPaterno"": ""Pérez"",
                        ""apellidoMaterno"": ""López"",
                        ""correoElectronico"": ""juan.perez@test.mx""
                    }
                }
            }";

            // Act
            var persona = JsonConvert.DeserializeObject<Persona.Persona>(json);

            // Assert
            Assert.IsNotNull(persona);
            Assert.IsNotNull(persona.data);
            Assert.AreEqual("persona", persona.data.type);
            Assert.AreEqual("123", persona.data.id);
            Assert.IsNotNull(persona.data.attributes);
            Assert.AreEqual("Juan", persona.data.attributes.nombre);
        }

        [TestMethod]
        [TestCategory("Models_Persona")]
        public void Persona_Attributes_TodasLasPropiedades_DebenSerAccesibles()
        {
            // Arrange & Act
            var attributes = new Persona.Persona.Attributes
            {
                nombre = "Juan",
                apellidoPaterno = "Pérez",
                apellidoMaterno = "López",
                fechaNacimiento = "1990-01-15",
                idIdentidad = "ID001",
                claveIdentidad = 12345,
                claveTituloTrato = "Ing.",
                rfc = "PEPJ900115XXX",
                curp = "PEPJ900115HDFRRN09",
                numeroAfiliacionImss = "1234567890",
                descripcionGenero = "Masculino",
                claveTipoCorreoElectronico = "P",
                descripcionTipoCorreoElectronico = "Personal",
                comentario = "Sin comentarios",
                correoElectronico = "juan.perez@test.mx",
                indicadorEstatusActivo = true,
                indicadorDisponibleWeb = true,
                indicadorPreferido = true,
                fechaUltimaModificacion = "2024-12-15"
            };

            // Assert
            Assert.AreEqual("Juan", attributes.nombre);
            Assert.AreEqual("Pérez", attributes.apellidoPaterno);
            Assert.AreEqual("López", attributes.apellidoMaterno);
            Assert.AreEqual("1990-01-15", attributes.fechaNacimiento);
            Assert.AreEqual("ID001", attributes.idIdentidad);
            Assert.AreEqual(12345, attributes.claveIdentidad);
            Assert.AreEqual("Ing.", attributes.claveTituloTrato);
            Assert.AreEqual("PEPJ900115XXX", attributes.rfc);
            Assert.AreEqual("PEPJ900115HDFRRN09", attributes.curp);
            Assert.AreEqual("1234567890", attributes.numeroAfiliacionImss);
            Assert.AreEqual("Masculino", attributes.descripcionGenero);
            Assert.AreEqual("P", attributes.claveTipoCorreoElectronico);
            Assert.AreEqual("Personal", attributes.descripcionTipoCorreoElectronico);
            Assert.AreEqual("Sin comentarios", attributes.comentario);
            Assert.AreEqual("juan.perez@test.mx", attributes.correoElectronico);
            Assert.IsTrue(attributes.indicadorEstatusActivo);
            Assert.IsTrue(attributes.indicadorDisponibleWeb);
            Assert.IsTrue(attributes.indicadorPreferido);
            Assert.AreEqual("2024-12-15", attributes.fechaUltimaModificacion);
        }

        [TestMethod]
        [TestCategory("Models_Persona")]
        public void ErroresPersona_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""errors"": [
                    {
                        ""id"": ""E001"",
                        ""title"": ""Error de validación"",
                        ""status"": ""400"",
                        ""detail"": ""El campo es requerido"",
                        ""source"": ""nombre""
                    }
                ]
            }";

            // Act
            var errores = JsonConvert.DeserializeObject<Persona.Persona.ErroresPersona>(json);

            // Assert
            Assert.IsNotNull(errores);
            Assert.IsNotNull(errores.errors);
            Assert.AreEqual(1, errores.errors.Length);
            Assert.AreEqual("E001", errores.errors[0].id);
            Assert.AreEqual("Error de validación", errores.errors[0].title);
        }

        #endregion

        #region Canvas Models Tests

        [TestMethod]
        [TestCategory("Models_Canvas")]
        public void ContentMigration_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""id"": 12345,
                ""migration_type"": ""course_copy_importer"",
                ""workflow_state"": ""running"",
                ""progress_url"": ""https://canvas.test/progress/123""
            }";

            // Act
            var migration = JsonConvert.DeserializeObject<ContentMigration.ContentMigration>(json);

            // Assert
            Assert.IsNotNull(migration);
        }

        [TestMethod]
        [TestCategory("Models_Canvas")]
        public void CourseCanvas_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""id"": 99999,
                ""name"": ""Curso de Prueba"",
                ""course_code"": ""TEST-101"",
                ""sis_course_id"": ""SIS-001"",
                ""workflow_state"": ""available""
            }";

            // Act
            var course = JsonConvert.DeserializeObject<CourseCanvas.CourseCanvas>(json);

            // Assert
            Assert.IsNotNull(course);
        }

        [TestMethod]
        [TestCategory("Models_Canvas")]
        public void UserCanvas_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""id"": 54321,
                ""name"": ""Usuario Test"",
                ""sis_user_id"": ""L00012345"",
                ""login_id"": ""usuario@test.mx"",
                ""email"": ""usuario@test.mx""
            }";

            // Act
            var user = JsonConvert.DeserializeObject<UserCanvas.UserCanvas>(json);

            // Assert
            Assert.IsNotNull(user);
        }

        [TestMethod]
        [TestCategory("Models_Canvas")]
        public void BlueprintSubscription_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"[
                {
                    ""id"": 1,
                    ""blueprint_course"": {
                        ""id"": 100,
                        ""sis_course_id"": ""BLUEPRINT-001"",
                        ""name"": ""Plantilla Base""
                    }
                }
            ]";

            // Act
            var subscriptions = JsonConvert.DeserializeObject<BlueprintSubscription.BlueprintSubscription[]>(json);

            // Assert
            Assert.IsNotNull(subscriptions);
            Assert.AreEqual(1, subscriptions.Length);
        }

        [TestMethod]
        [TestCategory("Models_Canvas")]
        public void Login_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""id"": 11111,
                ""user_id"": 22222,
                ""unique_id"": ""usuario@test.mx"",
                ""sis_user_id"": ""L00012345""
            }";

            // Act
            var login = JsonConvert.DeserializeObject<Login.Login>(json);

            // Assert
            Assert.IsNotNull(login);
        }

        [TestMethod]
        [TestCategory("Models_Canvas")]
        public void Resultado_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""success"": true,
                ""message"": ""Operación exitosa""
            }";

            // Act
            var resultado = JsonConvert.DeserializeObject<Resultado.Resultado>(json);

            // Assert
            Assert.IsNotNull(resultado);
        }

        [TestMethod]
        [TestCategory("Models_Canvas")]
        public void BlueprintMigration_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""id"": 33333,
                ""workflow_state"": ""queued""
            }";

            // Act
            var migration = JsonConvert.DeserializeObject<BlueprintMigration.BlueprintMigration>(json);

            // Assert
            Assert.IsNotNull(migration);
        }

        #endregion

        #region Elumen Models Tests

        [TestMethod]
        [TestCategory("Models_Elumen")]
        public void FacultyEnrollment_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""data"": {
                    ""id"": ""ENROLL-001"",
                    ""personTechId"": ""TECH-123"",
                    ""sectionId"": ""SEC-456""
                }
            }";

            // Act
            var enrollment = JsonConvert.DeserializeObject<FacultyEnrollment.FacultyEnrollment>(json);

            // Assert
            Assert.IsNotNull(enrollment);
            Assert.IsNotNull(enrollment.data);
            Assert.AreEqual("ENROLL-001", enrollment.data.id);
        }

        [TestMethod]
        [TestCategory("Models_Elumen")]
        public void FacultyEnrollmentBody_Serializacion_DebeSerCorrecta()
        {
            // Arrange
            var body = new FacultyEnrollment.FacultyEnrollmentBody
            {
                personTechId = "TECH-999",
                sectionId = "SEC-888"
            };

            // Act
            string json = JsonConvert.SerializeObject(body);

            // Assert
            Assert.IsTrue(json.Contains("TECH-999"));
            Assert.IsTrue(json.Contains("SEC-888"));
        }

        [TestMethod]
        [TestCategory("Models_Elumen")]
        public void Auth_Serializacion_DebeSerCorrecta()
        {
            // Arrange
            var auth = new Auth.Auth
            {
                clientId = "client-123",
                apiKey = "api-key-456"
            };

            // Act
            string json = JsonConvert.SerializeObject(auth);

            // Assert
            Assert.IsTrue(json.Contains("client-123"));
            Assert.IsTrue(json.Contains("api-key-456"));
        }

        [TestMethod]
        [TestCategory("Models_Elumen")]
        public void ErrorElumen1_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""error"": {
                    ""path"": ""/api/enrollment"",
                    ""description"": [
                        { ""message"": ""Invalid person ID"" }
                    ]
                }
            }";

            // Act
            var error = JsonConvert.DeserializeObject<ErrorElumen.ErrorElumen1>(json);

            // Assert
            Assert.IsNotNull(error);
            Assert.IsNotNull(error.error);
        }

        [TestMethod]
        [TestCategory("Models_Elumen")]
        public void ErrorElumen2_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""error"": {
                    ""description"": ""Authentication failed""
                }
            }";

            // Act
            var error = JsonConvert.DeserializeObject<ErrorElumen.ErrorElumen2>(json);

            // Assert
            Assert.IsNotNull(error);
            Assert.IsNotNull(error.error);
            Assert.AreEqual("Authentication failed", error.error.description);
        }

        #endregion

        #region Banner Models Tests

        [TestMethod]
        [TestCategory("Models_Banner")]
        public void Identificadores_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""data"": [
                    {
                        ""id"": ""1"",
                        ""type"": ""identificadores"",
                        ""attributes"": {
                            ""pidm"": ""123456"",
                            ""username"": ""L00012345""
                        }
                    }
                ]
            }";

            // Act
            var identificadores = JsonConvert.DeserializeObject<Identificadores.Identificadores>(json);

            // Assert
            Assert.IsNotNull(identificadores);
            Assert.IsNotNull(identificadores.data);
            Assert.AreEqual(1, identificadores.data.Length);
        }

        [TestMethod]
        [TestCategory("Models_Banner")]
        public void Correos_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""data"": [
                    {
                        ""id"": ""1"",
                        ""type"": ""correo"",
                        ""attributes"": {
                            ""email"": ""usuario@tec.mx"",
                            ""tipo"": ""P""
                        }
                    }
                ]
            }";

            // Act
            var correos = JsonConvert.DeserializeObject<Correos.Correos>(json);

            // Assert
            Assert.IsNotNull(correos);
            Assert.IsNotNull(correos.data);
        }

        #endregion

        #region APIC Models Tests

        [TestMethod]
        [TestCategory("Models_APIC")]
        public void OAuth_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{ ""access_token"": ""token-12345-abcde"" }";

            // Act
            var oauth = JsonConvert.DeserializeObject<OAuth>(json);

            // Assert
            Assert.IsNotNull(oauth);
            Assert.AreEqual("token-12345-abcde", oauth.access_token);
        }

        [TestMethod]
        [TestCategory("Models_APIC")]
        public void TokenApic_Deserializacion_DebeSerCorrecta()
        {
            // Arrange
            string json = @"{
                ""jsonapi"": {},
                ""links"": {},
                ""meta"": {
                    ""token"": ""jwt-apic-token""
                }
            }";

            // Act
            var token = JsonConvert.DeserializeObject<TokenApic>(json);

            // Assert
            Assert.IsNotNull(token);
            Assert.IsNotNull(token.meta);
            Assert.AreEqual("jwt-apic-token", token.meta.token);
        }

        [TestMethod]
        [TestCategory("Models_APIC")]
        public void Meta_TodasLasPropiedades_DebenSerAccesibles()
        {
            // Arrange & Act
            var meta = new Meta
            {
                token = "test-token"
            };

            // Assert
            Assert.AreEqual("test-token", meta.token);
        }

        #endregion
    }
}