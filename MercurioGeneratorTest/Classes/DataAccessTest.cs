using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using Classes.DataAccess;

namespace MercurioGeneratorTest.Classes
{
    [TestClass]
    public class DataAccessTest
    {
        [TestMethod]
        public void GetDatosSolicitud_ReturnsDatosDeSolicitud()
        {
            int idSolicitud = 70172;
            var result = DataAccess.GetDatosSolicitud(idSolicitud);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetDatosSolicitud_Should_Handle_CommandException()
        {
            int idSolicitud = 0;
            var result = DataAccess.GetDatosSolicitud(idSolicitud);

            // Assert
            Assert.IsNotNull(result); 
        }

        [TestMethod]
        public void GetPIDM_ReturnsPIDM()
        {
            string username = "@00000001";
            var result = DataAccess.GetPIDM(username);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetPIDM_Should_Handle_CommandException()
        {
            // Act
            var result = DataAccess.GetPIDM("");

            // Assert
            Assert.IsNotNull(result); 
        }

        [TestMethod]
        public void GetSolicitudesPorGenerar_ReturnsSolicitudesPorGenerar()
        {
            string tipo = "A";
            var result = DataAccess.GetSolicitudesPorGenerar(tipo);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetSolicitudesPorGenerar_Should_Handle_CommandException()
        {
            // Act
            var result = DataAccess.GetSolicitudesPorGenerar("24fdsfsd");

            // Assert
            Assert.IsNotNull(result); 
        }

        [TestMethod]
        public void GetInstruccionesPorSolicitud_ReturnsInstruccionesPorSolicitus()
        {
            int idSolicitud = 70173;
            string claveEstatus = "Terminada";
            var result = DataAccess.GetInstruccionesPorSolicitud(idSolicitud, claveEstatus);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetInstruccionesPorSolicitud_Should_Handle_CommandException()
        {
            // Act
            var result = DataAccess.GetInstruccionesPorSolicitud(0, "2adfasd4");

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetBlueprintsPorSolicitud_ReturnsBlueprintsPorSolicitud()
        {
            int idSolicitud = 70173;
            string claveEstatus = "Terminada";
            var result = DataAccess.GetBlueprintsPorSolicitud(idSolicitud, claveEstatus);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetBlueprintsPorSolicitud_Should_Handle_CommandException()
        {
            // Act
            var result = DataAccess.GetBlueprintsPorSolicitud(0, "244444");

            // Assert
            Assert.IsNotNull(result); // Asegúrate de que no sea null
        }

        [TestMethod]
        public void UpdateInstruccion_ReturnsResultadoDeUpdateInstruccion()
        {
            Instruccion.Instruccion instruccion = new Instruccion.Instruccion()
            {
                IdInstruccion = 2486698,
                ClaveEstatus = "Terminada",
                Observaciones = "La instrucción se procesó exitosamente"
            };

            var result = DataAccess.UpdateInstruccion(instruccion);
            Assert.AreNotEqual(result, "");
        }

        [TestMethod]
        public void UpdateInstruccion_Should_Handle_CommandException()
        {
            Instruccion.Instruccion instruccion = new Instruccion.Instruccion()
            {
                IdInstruccion = 0,
                ClaveEstatus = "",
                Observaciones = ""
            };

            // Act
            var result = DataAccess.UpdateInstruccion(instruccion);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void UpdateInstruccionPorSolicitud_ReturnsResultadoInstruccionPorSolicitud()
        {
            string claveEstatus = "Terminada";
            string observaciones = "La instrucción se procesó exitosamente";
            int idSolicitud = 70172;
            string claveTipoError = "";
            string claveEstatusActual = "Terminada";
            var result = DataAccess.UpdateInstruccionPorSolicitud(claveEstatus, observaciones, idSolicitud, claveTipoError, claveEstatusActual);
            Assert.AreNotEqual("", result);
        }

        [TestMethod]
        public void UpdateInstruccionPorSolicitud_Should_Handle_CommandException()
        {
            string claveEstatus = "";
            string observaciones = "";
            int idSolicitud = 0;
            string claveTipoError = "";
            string claveEstatusActual = "";

            // Act
            var result = DataAccess.UpdateInstruccionPorSolicitud(claveEstatus, observaciones, idSolicitud, claveTipoError, claveEstatusActual);

            // Assert
            Assert.IsNotNull(result); 
        }

        [TestMethod]
        public void UpdateInstruccionPorBlueprint_ReturnsResultadoInstruccionPorBlueprint()
        {
            string claveEstatus = "Terminada";
            string observaciones = "La instrucción se procesó exitosamente";
            int idSolicitud = 70172;
            string claveTipoError = "";
            string claveEstatusActual = "Terminada";
            string blueprint = "WA.PUE2372";
            var result = DataAccess.UpdateInstruccionPorBlueprint(claveEstatus, observaciones, idSolicitud, claveTipoError, claveEstatusActual, blueprint);
            Assert.AreNotEqual("", result);
        }

        [TestMethod]
        public void UpdateInstruccionPorBlueprint_Should_Handle_CommandException()
        {
            string claveEstatus = "";
            string observaciones = "";
            int idSolicitud = 0;
            string claveTipoError = "";
            string claveEstatusActual = "";
            string blueprint = "";

            // Act
            var result = DataAccess.UpdateInstruccionPorBlueprint(claveEstatus, observaciones, idSolicitud, claveTipoError, claveEstatusActual, blueprint);

            // Assert
            Assert.IsNotNull(result); 
        }

        [TestMethod]
        public void UpdateSolicitud_ReturnsResultadoSolicitud()
        {
            int idSolicitud = 70172;
            string claveEstatus = "Terminada";
            string observaciones = "La instrucción se procesó exitosamente";
            string claveTipoError = "";
            var result = DataAccess.UpdateSolicitud(idSolicitud, claveEstatus, observaciones, claveTipoError);
            Assert.AreNotEqual("", result);
        }

        [TestMethod]
        public void UpdateSolicitud_Should_Handle_CommandException()
        {
            int idSolicitud = 0;
            string claveEstatus = "";
            string observaciones = "";
            string claveTipoError = "";

            // Act
            var result = DataAccess.UpdateSolicitud(idSolicitud, claveEstatus, observaciones, claveTipoError);

            // Assert
            Assert.IsNotNull(result); 
        }

        [TestMethod]
        public void SaveUnificaciones_ReturnsResultadoSaveUnificaciones()
        {
            List<Unificacion.Unificacion> unificaciones = new List<Unificacion.Unificacion>();
            int idPlataforma = 1;
            var result = DataAccess.SaveUnificaciones(unificaciones, idPlataforma);
            Assert.AreNotEqual("", result);
        }

        [TestMethod]
        public void SaveUnificaciones_Should_Handle_CommandException()
        {
            // Act
            var result = DataAccess.SaveUnificaciones(new List<Unificacion.Unificacion>(), 0);

            // Assert
            Assert.IsNotNull(result); // Asegúrate de que no sea null
        }

        #region Tests de Integración REALES - DataAccess

        /// <summary>
        /// Test de integración REAL - GetSolicitudesPorGenerar para todos los tipos
        /// CUBRE: Líneas del método GetSolicitudesPorGenerar con datos reales
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_RealDB")]
        public void Integration_GetSolicitudesPorGenerar_TodosLosTipos_DebeRetornarLista()
        {
            // Arrange - Los 4 tipos que maneja el sistema
            var tipos = new[] { "", "A", "B", "C" };

            // Act & Assert
            foreach (var tipo in tipos)
            {
                var resultado = DataAccess.GetSolicitudesPorGenerar(tipo);
                Assert.IsNotNull(resultado, $"Resultado para tipo '{tipo}' no debe ser null");
            }
        }

        /// <summary>
        /// Test de integración REAL - GetDatosSolicitud con ID real
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_RealDB")]
        public void Integration_GetDatosSolicitud_ConIDReal_DebeRetornarDatos()
        {
            // Arrange - Usar un ID de solicitud que exista
            int idSolicitud = 70172; // El que usaste antes

            // Act
            var resultado = DataAccess.GetDatosSolicitud(idSolicitud);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
        }

        /// <summary>
        /// Test de integración REAL - GetInstruccionesPorSolicitud
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_RealDB")]
        public void Integration_GetInstruccionesPorSolicitud_ConDatosReales_DebeRetornarLista()
        {
            // Arrange
            int idSolicitud = 70173;
            var estatuses = new[] { "Terminada", "Validacion", "Error" };

            // Act & Assert
            foreach (var estatus in estatuses)
            {
                var resultado = DataAccess.GetInstruccionesPorSolicitud(idSolicitud, estatus);
                Assert.IsNotNull(resultado, $"Resultado para estatus '{estatus}' no debe ser null");
            }
        }

        /// <summary>
        /// Test de integración REAL - GetBlueprintsPorSolicitud
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_RealDB")]
        public void Integration_GetBlueprintsPorSolicitud_ConDatosReales_DebeRetornarLista()
        {
            // Arrange
            int idSolicitud = 70173;
            string claveEstatus = "Terminada";

            // Act
            var resultado = DataAccess.GetBlueprintsPorSolicitud(idSolicitud, claveEstatus);

            // Assert
            Assert.IsNotNull(resultado, "El resultado no debe ser null");
        }

        /// <summary>
        /// Test de integración REAL - GetPIDM con diferentes usernames
        /// </summary>
        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_RealDB")]
        public void Integration_GetPIDM_ConVariosUsernames_DebeRetornarPIDM()
        {
            // Arrange
            var usernames = new[] { "@00000001", "L00000001", "A00000001" };

            // Act & Assert
            foreach (var username in usernames)
            {
                var resultado = DataAccess.GetPIDM(username);
                Assert.IsNotNull(resultado, $"Resultado para {username} no debe ser null");
            }
        }

        #endregion
    }
}
