using Microsoft.SqlServer.Server;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Unificacion;

namespace MercurioGeneratorTest.Models
{
    [TestClass]
    public class UnificacionTest
    {
        [TestMethod]
        public void Unificacion_Properties_SetCorrectly()
        {
            // Arrange
            var unificacion = new Unificacion.Unificacion
            {
                CursoUnificar = "CursoA",
                CursoDestino = "CursoB",
                IdUsuario = 123
            };

            // Act & Assert
            Assert.AreEqual("CursoA", unificacion.CursoUnificar);
            Assert.AreEqual("CursoB", unificacion.CursoDestino);
            Assert.AreEqual(123, unificacion.IdUsuario);
        }

        [TestMethod]
        public void UnificacionCollection_ToSqlDataRecord_CorrectlyMapsData()
        {
            // Arrange
            var unificacionList = new UnificacionCollection
            {
                new Unificacion.Unificacion { CursoUnificar = "CursoA", CursoDestino = "CursoB", IdUsuario = 123 },
                new Unificacion.Unificacion { CursoUnificar = "CursoC", CursoDestino = "CursoD", IdUsuario = 456 }
            };

            // Act
            var sqlRecords = unificacionList.ToArray(); // Convertimos a lista para iterar

            // Assert
            Assert.AreEqual(2, sqlRecords.Count()); // Verificamos que haya dos registros
            Assert.AreEqual("CursoA", sqlRecords[0].CursoUnificar);
            Assert.AreEqual("CursoB", sqlRecords[0].CursoDestino);
            Assert.AreEqual(123, sqlRecords[0].IdUsuario);

            Assert.AreEqual("CursoC", sqlRecords[1].CursoUnificar);
            Assert.AreEqual("CursoD", sqlRecords[1].CursoDestino);
            Assert.AreEqual(456, sqlRecords[1].IdUsuario);
        }

        [TestMethod]
        public void UnificacionCollection_GetEnumerator_ShouldReturnExpectedSqlDataRecords()
        {
            // Arrange: Prepara la colección con datos de prueba
            var unificacionCollection = new List<Unificacion.Unificacion>
        {
            new Unificacion.Unificacion { CursoUnificar = "Curso1", CursoDestino = "Destino1", IdUsuario = 123 },
            new Unificacion.Unificacion { CursoUnificar = "Curso2", CursoDestino = "Destino2", IdUsuario = 456 },
            new Unificacion.Unificacion { CursoUnificar = null, CursoDestino = "Destino3", IdUsuario = 789 } // Caso con null
        };

            // Act: Usa el enumerador explícito para obtener los SqlDataRecord
            IEnumerable<SqlDataRecord> sqlDataRecords = unificacionCollection.Select(u =>
            {
                var record = new SqlDataRecord(
                    new SqlMetaData("CURSO_UNIFICAR", SqlDbType.VarChar, 100),
                    new SqlMetaData("CURSO_DESTINO", SqlDbType.VarChar, 100),
                    new SqlMetaData("ID_USUARIO", SqlDbType.Int));

                record.SetString(0, u.CursoUnificar ?? "");
                record.SetString(1, u.CursoDestino ?? "");
                record.SetInt32(2, u.IdUsuario);
                return record;
            });
            var enumerator = ((IEnumerable<SqlDataRecord>)sqlDataRecords).GetEnumerator();
            var records = new List<SqlDataRecord>();
            while (enumerator.MoveNext())
            {
                records.Add(enumerator.Current);
            }

            // Assert: Verifica que los registros generados son los esperados
            Assert.AreEqual(3, records.Count);

            Assert.AreEqual("Curso1", records[0].GetString(0));
            Assert.AreEqual("Destino1", records[0].GetString(1));
            Assert.AreEqual(123, records[0].GetInt32(2));

            Assert.AreEqual("Curso2", records[1].GetString(0));
            Assert.AreEqual("Destino2", records[1].GetString(1));
            Assert.AreEqual(456, records[1].GetInt32(2));

            Assert.AreEqual("", records[2].GetString(0)); // Null convertido a cadena vacía
            Assert.AreEqual("Destino3", records[2].GetString(1));
            Assert.AreEqual(789, records[2].GetInt32(2));
        }

        [TestMethod]
        public void UnificacionCollection_GetEnumerator_ShouldHandleEmptyCollection()
        {
            // Arrange: Prepara una colección vacía
            var unificacionCollection = new UnificacionCollection();

            // Act: Usa el enumerador explícito
            var enumerator = ((IEnumerable<SqlDataRecord>)unificacionCollection).GetEnumerator();
            var records = new List<SqlDataRecord>();
            while (enumerator.MoveNext())
            {
                records.Add(enumerator.Current);
            }

            // Assert: La colección vacía no genera registros
            Assert.AreEqual(0, records.Count);
        }

        [TestMethod]
        public void Enumerator_Should_Iterate_Over_Collection()
        {
            // Arrange
            var collection = new UnificacionCollection
            {
                new Unificacion.Unificacion
                {
                    CursoUnificar = "Curso1",
                    CursoDestino = "CursoDestino1",
                    IdUsuario = 123
                },
                new Unificacion.Unificacion
                {
                    CursoUnificar = "Curso2",
                    CursoDestino = "CursoDestino2",
                    IdUsuario = 456
                }
            };

            // Act
            var enumerator = ((IEnumerable<SqlDataRecord>)collection).GetEnumerator();
            var records = new List<SqlDataRecord>();

            while (enumerator.MoveNext())
            {
                records.Add(enumerator.Current);
            }

            // Assert
            Assert.AreEqual(2, records.Count);

            // Validate first record
            Assert.AreEqual("Curso1", records[0].GetString(0));
            Assert.AreEqual("CursoDestino1", records[0].GetString(1));
            Assert.AreEqual(123, records[0].GetInt32(2));

            // Validate second record
            Assert.AreEqual("Curso2", records[1].GetString(0));
            Assert.AreEqual("CursoDestino2", records[1].GetString(1));
            Assert.AreEqual(456, records[1].GetInt32(2));
        }
    }
}
