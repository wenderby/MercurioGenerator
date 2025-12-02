using Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using static Persona.Persona;

namespace MercurioGeneratorTest.Models.MDM
{
    [TestClass]
    public class PersonaTest
    {
        [TestMethod]
        public void Data_Properties_SetCorrectly()
        {
            // Arrange

            var persona = new Persona.Persona();
            var data = new Persona.Persona.Data();

            data = new Persona.Persona.Data
            {
                type = "persona",
                id = "123",
                attributes = new Attributes
                {
                    nombre = "Juan",
                    apellidoPaterno = "Perez",
                    apellidoMaterno = "Lopez",
                    fechaNacimiento = "1990-01-01",
                    idIdentidad = "ID001",
                    claveIdentidad = 12345,
                    claveTituloTrato = "Sr.",
                    rfc = "XAXX010101000",
                    curp = "PELA900101HDFRRN02",
                    numeroAfiliacionImss = "1234567890",
                    descripcionGenero = "Masculino",
                    claveTipoCorreoElectronico = "1",
                    descripcionTipoCorreoElectronico = "Personal",
                    comentario = "Comentario de prueba",
                    correoElectronico = "juan.perez@example.com",
                    indicadorEstatusActivo = true,
                    indicadorDisponibleWeb = false,
                    indicadorPreferido = true,
                    fechaUltimaModificacion = "2024-12-10"
                },
                relationships = new Relationships
                {
                    afiliacionAlumno = new Identificador
                    {
                        data = new Persona.Persona.Data
                        {
                            type = "alumno",
                            id = "A123"
                        }
                    }
                }
            };

            persona.data = data;

            persona.included.Append(data);

            // Act & Assert
            Assert.AreEqual("persona", data.type);
            Assert.AreEqual("123", data.id);
            Assert.AreEqual("Juan", data.attributes.nombre);
            Assert.AreEqual("Perez", data.attributes.apellidoPaterno);
            Assert.AreEqual("Lopez", data.attributes.apellidoMaterno);
            Assert.AreEqual("1990-01-01", data.attributes.fechaNacimiento);
            Assert.AreEqual("ID001", data.attributes.idIdentidad);
            Assert.AreEqual(12345, data.attributes.claveIdentidad);
            Assert.AreEqual("Sr.", data.attributes.claveTituloTrato);
            Assert.AreEqual("XAXX010101000", data.attributes.rfc);
            Assert.AreEqual("PELA900101HDFRRN02", data.attributes.curp);
            Assert.AreEqual("1234567890", data.attributes.numeroAfiliacionImss);
            Assert.AreEqual("Masculino", data.attributes.descripcionGenero);
            Assert.AreEqual("1", data.attributes.claveTipoCorreoElectronico);
            Assert.AreEqual("Personal", data.attributes.descripcionTipoCorreoElectronico);
            Assert.AreEqual("Comentario de prueba", data.attributes.comentario);
            Assert.AreEqual("juan.perez@example.com", data.attributes.correoElectronico);
            Assert.IsTrue(data.attributes.indicadorEstatusActivo);
            Assert.IsFalse(data.attributes.indicadorDisponibleWeb);
            Assert.IsTrue(data.attributes.indicadorPreferido);
            Assert.AreEqual("2024-12-10", data.attributes.fechaUltimaModificacion);
            Assert.AreEqual("alumno", data.relationships.afiliacionAlumno.data.type);
            Assert.AreEqual("A123", data.relationships.afiliacionAlumno.data.id);
        }

        [TestMethod]
        public void ErrorPersona_SetCorrectly()
        {
            // Arrange
            var error = new ErrorPersona
            {
                id = "E123",
                title = "Error en datos",
                status = "400",
                detail = "Detalles del error",
                source = "Fuente del error"
            };

            // Act & Assert
            Assert.AreEqual("E123", error.id);
            Assert.AreEqual("Error en datos", error.title);
            Assert.AreEqual("400", error.status);
            Assert.AreEqual("Detalles del error", error.detail);
            Assert.AreEqual("Fuente del error", error.source);
        }

        [TestMethod]
        public void ErroresPersona_SetCorrectly()
        {
            // Arrange
            var erroresPersona = new ErroresPersona
            {
                errors = new[] {
                    new ErrorPersona
                    {
                        id = "E123",
                        title = "Error en datos",
                        status = "400",
                        detail = "Detalles del error",
                        source = "Fuente del error"
                    }
                }
            };

            // Act & Assert
            Assert.AreEqual(1, erroresPersona.errors.Length);
            Assert.AreEqual("E123", erroresPersona.errors[0].id);
            Assert.AreEqual("Error en datos", erroresPersona.errors[0].title);
        }

        [TestMethod]
        public void Relationships_SetCorrectly()
        {
            // Arrange
            var relationships = new Relationships
            {
                afiliacionAlumno = new Identificador
                {
                    data = new Persona.Persona.Data
                    {
                        type = "alumno",
                        id = "A123"
                    }
                },
                afiliacionPadre = new Identificador
                {
                    data = new Persona.Persona.Data
                    {
                        type = "padre",
                        id = "P123"
                    }
                },
                afiliacionColaborador = new Identificador
                {
                    data = new Persona.Persona.Data
                    {
                        type = "colaborador",
                        id = "CO123"
                    }
                },
                afiliacionPersonaFisicaExterna = new Identificador
                {
                    data = new Persona.Persona.Data
                    {
                        type = "fisicaExterna",
                        id = "FE123"
                    }
                },
                afiliacionPersonaFisica = new Identificador
                {
                    data = new Persona.Persona.Data
                    {
                        type = "fisica",
                        id = "F123"
                    }
                },
                Genero = new Identificador
                {
                    data = new Persona.Persona.Data
                    {
                        type = "genero",
                        id = "G123"
                    }
                },
                PoblacionNacimiento = new Identificador
                {
                    data = new Persona.Persona.Data
                    {
                        type = "poblacionNacimiento",
                        id = "PN123"
                    }
                },
                EstadoNacimiento = new Identificador
                {
                    data = new Persona.Persona.Data
                    {
                        type = "estadoNacimiento",
                        id = "EN123"
                    }
                },
                PaisNacimiento = new Identificador
                {
                    data = new Persona.Persona.Data
                    {
                        type = "paisNacmiento",
                        id = "PN123"
                    }
                },
                PaisNacionalidad = new Identificador
                {
                    data = new Persona.Persona.Data
                    {
                        type = "paisNacionalidad",
                        id = "PNC123"
                    }
                },
                CorreosElectronicosRelacionados = new Persona.Persona.Identificadores
                {
                    data = new Persona.Persona.Data[]
                    {
                        new Persona.Persona.Data{ type= "correo", id= "C123"}
                    }
                }
            };

            // Act & Assert
            Assert.AreEqual("alumno", relationships.afiliacionAlumno.data.type);
            Assert.AreEqual("A123", relationships.afiliacionAlumno.data.id);
            Assert.AreEqual("padre", relationships.afiliacionPadre.data.type);
            Assert.AreEqual("P123", relationships.afiliacionPadre.data.id);
        }
    }
}
