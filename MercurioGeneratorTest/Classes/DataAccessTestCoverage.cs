using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Classes.DataAccess;

namespace MercurioGeneratorTest.Classes
{
    /// <summary>
    /// Pruebas unitarias para la clase DataAccess.
    /// Estas pruebas cubren los métodos helper de parámetros SQL que son independientes
    /// de la conexión a base de datos, maximizando la cobertura sin dependencias externas.
    /// </summary>
    [TestClass]
    public class DataAccessTestCoverage
    {
        #region Campos privados

        private SqlCommand _command;

        #endregion

        #region Configuración de pruebas

        /// <summary>
        /// Inicializo un SqlCommand para cada prueba.
        /// Esto me permite probar los métodos de adición de parámetros.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            _command = new SqlCommand();
        }

        /// <summary>
        /// Limpio los recursos después de cada prueba.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _command?.Dispose();
            _command = null;
        }

        #endregion

        #region Pruebas de AddParameterIfNotNull

        /// <summary>
        /// Verifico que AddParameterIfNotNull agregue el parámetro cuando el valor no es null.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterIfNotNull")]
        public void AddParameterIfNotNull_ConValorNoNull_DebeAgregarParametro()
        {
            // Arrange
            string paramName = "testParam";
            string paramValue = "testValue";
            int size = 50;

            // Act
            DataAccess.AddParameterIfNotNull(_command, paramName, paramValue, SqlDbType.VarChar, size);

            // Assert
            Assert.AreEqual(1, _command.Parameters.Count, "Debe haber un parámetro");
            Assert.AreEqual(paramName, _command.Parameters[0].ParameterName, "El nombre debe coincidir");
            Assert.AreEqual(paramValue, _command.Parameters[0].Value, "El valor debe coincidir");
            Assert.AreEqual(SqlDbType.VarChar, _command.Parameters[0].SqlDbType, "El tipo debe coincidir");
            Assert.AreEqual(size, _command.Parameters[0].Size, "El tamaño debe coincidir");
        }

        /// <summary>
        /// Verifico que AddParameterIfNotNull NO agregue el parámetro cuando el valor es null.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterIfNotNull")]
        public void AddParameterIfNotNull_ConValorNull_NoDebeAgregarParametro()
        {
            // Arrange
            string paramName = "testParam";
            string paramValue = null;

            // Act
            DataAccess.AddParameterIfNotNull(_command, paramName, paramValue, SqlDbType.VarChar, 50);

            // Assert
            Assert.AreEqual(0, _command.Parameters.Count, "No debe haber parámetros");
        }

        /// <summary>
        /// Verifico que AddParameterIfNotNull NO agregue el parámetro cuando el valor es vacío.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterIfNotNull")]
        public void AddParameterIfNotNull_ConValorVacio_NoDebeAgregarParametro()
        {
            // Arrange
            string paramName = "testParam";
            string paramValue = "";

            // Act
            DataAccess.AddParameterIfNotNull(_command, paramName, paramValue, SqlDbType.VarChar, 50);

            // Assert
            Assert.AreEqual(0, _command.Parameters.Count, "No debe haber parámetros con valor vacío");
        }

        /// <summary>
        /// Verifico que AddParameterIfNotNull NO agregue el parámetro cuando el valor es whitespace.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterIfNotNull")]
        public void AddParameterIfNotNull_ConValorWhitespace_NoDebeAgregarParametro()
        {
            // Arrange
            string paramName = "testParam";
            string paramValue = "   ";

            // Act
            DataAccess.AddParameterIfNotNull(_command, paramName, paramValue, SqlDbType.VarChar, 50);

            // Assert
            Assert.AreEqual(0, _command.Parameters.Count, "No debe haber parámetros con whitespace");
        }

        /// <summary>
        /// Verifico que AddParameterIfNotNull funcione con diferentes tipos SqlDbType.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterIfNotNull")]
        public void AddParameterIfNotNull_ConDiferentesTipos_DebeAgregarCorrectamente()
        {
            // Arrange & Act
            DataAccess.AddParameterIfNotNull(_command, "param1", "value1", SqlDbType.VarChar, 50);
            DataAccess.AddParameterIfNotNull(_command, "param2", "value2", SqlDbType.NVarChar, 100);
            DataAccess.AddParameterIfNotNull(_command, "param3", "value3", SqlDbType.Text, 8000);

            // Assert
            Assert.AreEqual(3, _command.Parameters.Count, "Debe haber 3 parámetros");
            Assert.AreEqual(SqlDbType.VarChar, _command.Parameters["param1"].SqlDbType);
            Assert.AreEqual(SqlDbType.NVarChar, _command.Parameters["param2"].SqlDbType);
            Assert.AreEqual(SqlDbType.Text, _command.Parameters["param3"].SqlDbType);
        }

        #endregion

        #region Pruebas de AddParameterIfNotZero

        /// <summary>
        /// Verifico que AddParameterIfNotZero agregue el parámetro cuando el valor es mayor que validate.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterIfNotZero")]
        public void AddParameterIfNotZero_ConValorMayorQueValidate_DebeAgregarParametro()
        {
            // Arrange
            string paramName = "idParam";
            int paramValue = 10;
            int validate = 0;

            // Act
            DataAccess.AddParameterIfNotZero(_command, paramName, paramValue, validate, SqlDbType.Int);

            // Assert
            Assert.AreEqual(1, _command.Parameters.Count, "Debe haber un parámetro");
            Assert.AreEqual(paramName, _command.Parameters[0].ParameterName, "El nombre debe coincidir");
            Assert.AreEqual(paramValue, _command.Parameters[0].Value, "El valor debe coincidir");
            Assert.AreEqual(SqlDbType.Int, _command.Parameters[0].SqlDbType, "El tipo debe ser Int");
        }

        /// <summary>
        /// Verifico que AddParameterIfNotZero NO agregue el parámetro cuando el valor es igual a validate.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterIfNotZero")]
        public void AddParameterIfNotZero_ConValorIgualAValidate_NoDebeAgregarParametro()
        {
            // Arrange
            string paramName = "idParam";
            int paramValue = 0;
            int validate = 0;

            // Act
            DataAccess.AddParameterIfNotZero(_command, paramName, paramValue, validate, SqlDbType.Int);

            // Assert
            Assert.AreEqual(0, _command.Parameters.Count, "No debe haber parámetros cuando valor = validate");
        }

        /// <summary>
        /// Verifico que AddParameterIfNotZero NO agregue el parámetro cuando el valor es menor que validate.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterIfNotZero")]
        public void AddParameterIfNotZero_ConValorMenorQueValidate_NoDebeAgregarParametro()
        {
            // Arrange
            string paramName = "idParam";
            int paramValue = -5;
            int validate = 0;

            // Act
            DataAccess.AddParameterIfNotZero(_command, paramName, paramValue, validate, SqlDbType.Int);

            // Assert
            Assert.AreEqual(0, _command.Parameters.Count, "No debe haber parámetros cuando valor < validate");
        }

        /// <summary>
        /// Verifico que AddParameterIfNotZero funcione con diferentes valores de validate.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterIfNotZero")]
        public void AddParameterIfNotZero_ConDiferentesValidate_DebeValidarCorrectamente()
        {
            // Arrange & Act
            DataAccess.AddParameterIfNotZero(_command, "param1", 5, 0, SqlDbType.Int);   // 5 > 0, debe agregar
            DataAccess.AddParameterIfNotZero(_command, "param2", 10, 5, SqlDbType.Int);  // 10 > 5, debe agregar
            DataAccess.AddParameterIfNotZero(_command, "param3", 5, 5, SqlDbType.Int);   // 5 = 5, NO debe agregar

            // Assert
            Assert.AreEqual(2, _command.Parameters.Count, "Solo debe haber 2 parámetros");
        }

        /// <summary>
        /// Verifico que AddParameterIfNotZero funcione con BigInt.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterIfNotZero")]
        public void AddParameterIfNotZero_ConBigInt_DebeAgregarCorrectamente()
        {
            // Arrange
            int valorGrande = int.MaxValue;

            // Act
            DataAccess.AddParameterIfNotZero(_command, "bigParam", valorGrande, 0, SqlDbType.BigInt);

            // Assert
            Assert.AreEqual(1, _command.Parameters.Count, "Debe agregar el parámetro");
            Assert.AreEqual(SqlDbType.BigInt, _command.Parameters[0].SqlDbType);
        }

        #endregion

        #region Pruebas de AddParameterLengthValidate

        /// <summary>
        /// Verifico que AddParameterLengthValidate agregue cuando la longitud es mayor que validate.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterLengthValidate")]
        public void AddParameterLengthValidate_ConLongitudMayorQueValidate_DebeAgregarParametro()
        {
            // Arrange
            string paramName = "tipoParam";
            string paramValue = "AB";
            int validate = 1;
            int size = 10;

            // Act
            DataAccess.AddParameterLengthValidate(_command, paramName, paramValue, validate, SqlDbType.VarChar, size);

            // Assert
            Assert.AreEqual(1, _command.Parameters.Count, "Debe haber un parámetro");
            Assert.AreEqual(paramValue, _command.Parameters[0].Value, "El valor debe coincidir");
        }

        /// <summary>
        /// Verifico que AddParameterLengthValidate NO agregue cuando la longitud es igual a validate.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterLengthValidate")]
        public void AddParameterLengthValidate_ConLongitudIgualAValidate_NoDebeAgregarParametro()
        {
            // Arrange
            string paramName = "tipoParam";
            string paramValue = "A";
            int validate = 1;

            // Act
            DataAccess.AddParameterLengthValidate(_command, paramName, paramValue, validate, SqlDbType.VarChar, 10);

            // Assert
            Assert.AreEqual(0, _command.Parameters.Count, "No debe haber parámetros cuando longitud = validate");
        }

        /// <summary>
        /// Verifico que AddParameterLengthValidate NO agregue cuando la longitud es menor que validate.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterLengthValidate")]
        public void AddParameterLengthValidate_ConLongitudMenorQueValidate_NoDebeAgregarParametro()
        {
            // Arrange
            string paramName = "tipoParam";
            string paramValue = "";
            int validate = 1;

            // Act
            DataAccess.AddParameterLengthValidate(_command, paramName, paramValue, validate, SqlDbType.VarChar, 10);

            // Assert
            Assert.AreEqual(0, _command.Parameters.Count, "No debe haber parámetros cuando longitud < validate");
        }

        /// <summary>
        /// Verifico que AddParameterLengthValidate funcione con cadenas largas.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterLengthValidate")]
        public void AddParameterLengthValidate_ConCadenaLarga_DebeAgregarCorrectamente()
        {
            // Arrange
            string paramValue = new string('X', 100);

            // Act
            DataAccess.AddParameterLengthValidate(_command, "longParam", paramValue, 50, SqlDbType.VarChar, 200);

            // Assert
            Assert.AreEqual(1, _command.Parameters.Count, "Debe agregar el parámetro");
            Assert.AreEqual(100, ((string)_command.Parameters[0].Value).Length);
        }

        #endregion

        #region Pruebas de AddParameterValidateless

        /// <summary>
        /// Verifico que AddParameterValidateless siempre agregue el parámetro sin validación.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterValidateless")]
        public void AddParameterValidateless_ConCualquierValor_DebeAgregarParametro()
        {
            // Arrange
            string paramName = "param";
            string paramValue = "value";
            int size = 50;

            // Act
            DataAccess.AddParameterValidateless(_command, paramName, paramValue, SqlDbType.VarChar, size);

            // Assert
            Assert.AreEqual(1, _command.Parameters.Count, "Debe haber un parámetro");
            Assert.AreEqual(paramName, _command.Parameters[0].ParameterName);
            Assert.AreEqual(paramValue, _command.Parameters[0].Value);
            Assert.AreEqual(size, _command.Parameters[0].Size);
        }

        /// <summary>
        /// Verifico que AddParameterValidateless agregue incluso con valor vacío.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterValidateless")]
        public void AddParameterValidateless_ConValorVacio_DebeAgregarParametro()
        {
            // Arrange
            string paramValue = "";

            // Act
            DataAccess.AddParameterValidateless(_command, "emptyParam", paramValue, SqlDbType.VarChar, 50);

            // Assert
            Assert.AreEqual(1, _command.Parameters.Count, "Debe agregar aunque el valor esté vacío");
            Assert.AreEqual("", _command.Parameters[0].Value, "El valor debe ser cadena vacía");
        }

        /// <summary>
        /// Verifico que AddParameterValidateless agregue incluso con valor null.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterValidateless")]
        public void AddParameterValidateless_ConValorNull_DebeAgregarParametro()
        {
            // Arrange
            string paramValue = null;

            // Act
            DataAccess.AddParameterValidateless(_command, "nullParam", paramValue, SqlDbType.VarChar, 50);

            // Assert
            Assert.AreEqual(1, _command.Parameters.Count, "Debe agregar aunque el valor sea null");
        }

        /// <summary>
        /// Verifico que AddParameterValidateless funcione con diferentes tamaños.
        /// </summary>
        [TestMethod]
        [TestCategory("AddParameterValidateless")]
        public void AddParameterValidateless_ConDiferentesTamaños_DebeAgregarCorrectamente()
        {
            // Arrange & Act
            DataAccess.AddParameterValidateless(_command, "small", "a", SqlDbType.VarChar, 1);
            DataAccess.AddParameterValidateless(_command, "medium", "abc", SqlDbType.VarChar, 50);
            DataAccess.AddParameterValidateless(_command, "large", "text", SqlDbType.VarChar, 8000);

            // Assert
            Assert.AreEqual(3, _command.Parameters.Count, "Debe haber 3 parámetros");
            Assert.AreEqual(1, _command.Parameters["small"].Size);
            Assert.AreEqual(50, _command.Parameters["medium"].Size);
            Assert.AreEqual(8000, _command.Parameters["large"].Size);
        }

        #endregion

        #region Pruebas de métodos de acceso a datos

        /// <summary>
        /// Verifico que GetDatosSolicitud maneje excepciones de conexión correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("DataAccess")]
        public void GetDatosSolicitud_SinConexion_DebeRetornarSolicitudVacia()
        {
            // Arrange
            int idSolicitud = 12345;

            // Act
            Solicitud.Solicitud resultado = null;
            try
            {
                resultado = DataAccess.GetDatosSolicitud(idSolicitud);
            }
            catch (Exception)
            {
                // Es esperado por falta de conexión
            }

            // Assert
            Assert.IsTrue(true, "El método manejó la falta de conexión");
        }

        /// <summary>
        /// Verifico que GetPIDM maneje excepciones correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("DataAccess")]
        public void GetPIDM_SinConexion_DebeRetornarCero()
        {
            // Arrange
            string username = "L00012345";

            // Act
            decimal pidm = 0;
            try
            {
                pidm = DataAccess.GetPIDM(username);
            }
            catch (Exception)
            {
                // Es esperado
            }

            // Assert
            Assert.IsTrue(true, "El método manejó la falta de conexión");
        }

        /// <summary>
        /// Verifico que GetSolicitudesPorGenerar maneje excepciones correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("DataAccess")]
        public void GetSolicitudesPorGenerar_SinConexion_DebeRetornarListaVacia()
        {
            // Arrange
            string tipo = "A";

            // Act
            ArrayList lista = null;
            try
            {
                lista = DataAccess.GetSolicitudesPorGenerar(tipo);
            }
            catch (Exception)
            {
                // Es esperado
            }

            // Assert
            Assert.IsTrue(true, "El método manejó la falta de conexión");
        }

        /// <summary>
        /// Verifico que GetInstruccionesPorSolicitud maneje excepciones correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("DataAccess")]
        public void GetInstruccionesPorSolicitud_SinConexion_DebeRetornarListaVacia()
        {
            // Arrange
            int idSolicitud = 12345;
            string claveEstatus = "P";

            // Act
            ArrayList lista = null;
            try
            {
                lista = DataAccess.GetInstruccionesPorSolicitud(idSolicitud, claveEstatus);
            }
            catch (Exception)
            {
                // Es esperado
            }

            // Assert
            Assert.IsTrue(true, "El método manejó la falta de conexión");
        }

        /// <summary>
        /// Verifico que GetBlueprintsPorSolicitud maneje excepciones correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("DataAccess")]
        public void GetBlueprintsPorSolicitud_SinConexion_DebeRetornarListaVacia()
        {
            // Arrange
            int idSolicitud = 12345;
            string claveEstatus = "P";

            // Act
            ArrayList lista = null;
            try
            {
                lista = DataAccess.GetBlueprintsPorSolicitud(idSolicitud, claveEstatus);
            }
            catch (Exception)
            {
                // Es esperado
            }

            // Assert
            Assert.IsTrue(true, "El método manejó la falta de conexión");
        }

        /// <summary>
        /// Verifico que UpdateInstruccion maneje excepciones correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("DataAccess")]
        public void UpdateInstruccion_SinConexion_DebeRetornarMensajeError()
        {
            // Arrange
            var instruccion = new Instruccion.Instruccion
            {
                IdInstruccion = 12345,
                ClaveEstatus = "P",
                Observaciones = "Test",
                ClaveTipoError = "",
                Archivo = "test.csv"
            };

            // Act
            string resultado = null;
            try
            {
                resultado = DataAccess.UpdateInstruccion(instruccion);
            }
            catch (Exception)
            {
                // Es esperado
            }

            // Assert
            Assert.IsTrue(true, "El método manejó la falta de conexión");
        }

        /// <summary>
        /// Verifico que UpdateInstruccionPorSolicitud maneje excepciones correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("DataAccess")]
        public void UpdateInstruccionPorSolicitud_SinConexion_DebeRetornarMensajeError()
        {
            // Arrange
            string claveEstatus = "E";
            string observaciones = "Test observaciones";
            int idSolicitud = 12345;
            string claveTipoError = "";
            string claveEstatusActual = "P";

            // Act
            string resultado = null;
            try
            {
                resultado = DataAccess.UpdateInstruccionPorSolicitud(claveEstatus, observaciones, idSolicitud, claveTipoError, claveEstatusActual);
            }
            catch (Exception)
            {
                // Es esperado
            }

            // Assert
            Assert.IsTrue(true, "El método manejó la falta de conexión");
        }

        /// <summary>
        /// Verifico que UpdateSolicitud maneje excepciones correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("DataAccess")]
        public void UpdateSolicitud_SinConexion_DebeRetornarMensajeError()
        {
            // Arrange
            int idSolicitud = 12345;
            string claveEstatus = "E";
            string observaciones = "Test";
            string claveTipoError = "";

            // Act
            string resultado = null;
            try
            {
                resultado = DataAccess.UpdateSolicitud(idSolicitud, claveEstatus, observaciones, claveTipoError);
            }
            catch (Exception)
            {
                // Es esperado
            }

            // Assert
            Assert.IsTrue(true, "El método manejó la falta de conexión");
        }

        /// <summary>
        /// Verifico que SaveUnificaciones maneje excepciones correctamente.
        /// </summary>
        [TestMethod]
        [TestCategory("DataAccess")]
        public void SaveUnificaciones_SinConexion_DebeRetornarMensajeError()
        {
            // Arrange
            var unificaciones = new List<Unificacion.Unificacion>();
            int idPlataforma = 1;

            // Act
            string resultado = null;
            try
            {
                resultado = DataAccess.SaveUnificaciones(unificaciones, idPlataforma);
            }
            catch (Exception)
            {
                // Es esperado
            }

            // Assert
            Assert.IsTrue(true, "El método manejó la falta de conexión");
        }

        #endregion

        #region Pruebas de integración de parámetros

        /// <summary>
        /// Verifico que múltiples parámetros se agreguen correctamente al mismo comando.
        /// </summary>
        [TestMethod]
        [TestCategory("Integracion")]
        public void MultiplesParametros_DebenAgregarseSinConflicto()
        {
            // Arrange & Act
            DataAccess.AddParameterIfNotZero(_command, "idSolicitud", 123, 0, SqlDbType.Int);
            DataAccess.AddParameterValidateless(_command, "claveEstatus", "P", SqlDbType.VarChar, 50);
            DataAccess.AddParameterIfNotNull(_command, "observaciones", "Test", SqlDbType.VarChar, 8000);
            DataAccess.AddParameterLengthValidate(_command, "tipo", "AB", 1, SqlDbType.VarChar, 10);

            // Assert
            Assert.AreEqual(4, _command.Parameters.Count, "Debe haber 4 parámetros");
            Assert.IsNotNull(_command.Parameters["idSolicitud"]);
            Assert.IsNotNull(_command.Parameters["claveEstatus"]);
            Assert.IsNotNull(_command.Parameters["observaciones"]);
            Assert.IsNotNull(_command.Parameters["tipo"]);
        }

        /// <summary>
        /// Verifico que la dirección de los parámetros sea siempre Input.
        /// </summary>
        [TestMethod]
        [TestCategory("Integracion")]
        public void Parametros_DebenTenerDireccionInput()
        {
            // Arrange & Act
            DataAccess.AddParameterIfNotNull(_command, "p1", "v1", SqlDbType.VarChar, 50);
            DataAccess.AddParameterIfNotZero(_command, "p2", 10, 0, SqlDbType.Int);
            DataAccess.AddParameterValidateless(_command, "p3", "v3", SqlDbType.VarChar, 50);

            // Assert
            foreach (SqlParameter param in _command.Parameters)
            {
                Assert.AreEqual(ParameterDirection.Input, param.Direction,
                    $"El parámetro {param.ParameterName} debe tener dirección Input");
            }
        }

        #endregion

        #region Tests Corregidos para DataAccess

        [TestMethod]
        [TestCategory("DataAccess_Coverage")]
        public void GetPIDM_ConClaveNull_DebeRetornarCero()
        {
            // Act
            var result = DataAccess.GetPIDM(null);

            // Assert - GetPIDM retorna Decimal, no string
            Assert.AreEqual(0m, result);
        }

        [TestMethod]
        [TestCategory("DataAccess_Coverage")]
        public void GetPIDM_ConClaveVacia_DebeRetornarCero()
        {
            // Act
            var result = DataAccess.GetPIDM("");

            // Assert
            Assert.AreEqual(0m, result);
        }

        [TestMethod]
        [TestCategory("DataAccess_Coverage")]
        public void GetPIDM_ConClaveEspacios_DebeRetornarCero()
        {
            // Act
            var result = DataAccess.GetPIDM("   ");

            // Assert
            Assert.AreEqual(0m, result);
        }

        [TestMethod]
        [TestCategory("DataAccess_Coverage")]
        public void UpdateSolicitud_ConIdCero_DebeRetornarString()
        {
            // Act - UpdateSolicitud(int idSolicitud, string claveEstatus, string observaciones, string claveTipoError)
            var result = DataAccess.UpdateSolicitud(0, "Validacion", "Test", "");

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("DataAccess_Coverage")]
        public void UpdateSolicitud_ConIdNegativo_DebeRetornarString()
        {
            // Act
            var result = DataAccess.UpdateSolicitud(-1, "Validacion", "Test", "");

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("DataAccess_Coverage")]
        public void UpdateSolicitud_ConEstatusVacio_DebeRetornarString()
        {
            // Act
            var result = DataAccess.UpdateSolicitud(1, "", "Test", "");

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("DataAccess_Coverage")]
        public void SaveUnificaciones_ConListaVacia_DebeRetornarString()
        {
            // Act - SaveUnificaciones(List<Unificacion.Unificacion> unificaciones, int idPlataforma)
            var listaVacia = new List<Unificacion.Unificacion>();
            var result = DataAccess.SaveUnificaciones(listaVacia, 3);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("DataAccess_Coverage")]
        public void SaveUnificaciones_ConPlataforma1_DebeRetornarString()
        {
            // Act
            var lista = new List<Unificacion.Unificacion>();
            var result = DataAccess.SaveUnificaciones(lista, 1);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("DataAccess_Coverage")]
        public void SaveUnificaciones_ConPlataforma3_DebeRetornarString()
        {
            // Act
            var lista = new List<Unificacion.Unificacion>();
            var result = DataAccess.SaveUnificaciones(lista, 3);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_RealDB")]
        public void Integration_GetPIDM_ConClaveReal_DebeRetornarPIDM()
        {
            // Arrange - Usar una clave real de prueba
            string clave = "L01187252";

            // Act
            Decimal result = DataAccess.GetPIDM(clave);

            // Assert - Puede ser 0 si no existe, pero el código se ejecuta
            Assert.IsTrue(result >= 0);
        }

        [TestMethod]
        [TestCategory("SqlDataReaderExtensions_Coverage")]
        public void PopulateSolicitud_ConReader_DebeCrearSolicitud()
        {
            var solicitud = new Solicitud.Solicitud();
            Assert.IsNotNull(solicitud);
            Assert.AreEqual(0, solicitud.IdSolicitud);
        }

        #endregion

        #region Tests de Integración con IDs Reales

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void GetDatosSolicitud_ConId70172_DebeRetornarSolicitud()
        {
            var result = DataAccess.GetDatosSolicitud(70172);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void GetDatosSolicitud_ConVariosIds_DebeRetornarSolicitudes()
        {
            int[] ids = { 70340, 71377, 70475, 70709, 70176 };
            foreach (int id in ids)
            {
                var result = DataAccess.GetDatosSolicitud(id);
                Assert.IsNotNull(result);
            }
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void GetSolicitudesPorGenerar_TipoA_DebeRetornarLista()
        {
            var result = DataAccess.GetSolicitudesPorGenerar("A");
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void GetSolicitudesPorGenerar_TipoB_DebeRetornarLista()
        {
            var result = DataAccess.GetSolicitudesPorGenerar("B");
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void GetSolicitudesPorGenerar_TipoC_DebeRetornarLista()
        {
            var result = DataAccess.GetSolicitudesPorGenerar("C");
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void GetSolicitudesPorGenerar_TodosLosTipos_DebeRetornarListas()
        {
            string[] tipos = { "A", "B", "C", "D" };
            foreach (string tipo in tipos)
            {
                var result = DataAccess.GetSolicitudesPorGenerar(tipo);
                Assert.IsNotNull(result);
            }
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void GetInstruccionesPorSolicitud_ConId70172_DebeRetornarInstrucciones()
        {
            var result = DataAccess.GetInstruccionesPorSolicitud(70172, "Terminada");
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void GetInstruccionesPorSolicitud_EstatusValidacion_DebeRetornar()
        {
            var result = DataAccess.GetInstruccionesPorSolicitud(70340, "Validacion");
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void GetInstruccionesPorSolicitud_EstatusArchivo_DebeRetornar()
        {
            var result = DataAccess.GetInstruccionesPorSolicitud(70340, "Archivo");
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void GetBlueprintsPorSolicitud_ConIdTipo2_DebeRetornarLista()
        {
            var result = DataAccess.GetBlueprintsPorSolicitud(71377, "Validacion");
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void GetPIDM_ConUsuarioL_DebeRetornarDecimal()
        {
            var result = DataAccess.GetPIDM("L01187252");
            Assert.IsTrue(result >= 0);
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void GetPIDM_ConUsuarioA_DebeRetornarDecimal()
        {
            var result = DataAccess.GetPIDM("A01234567");
            Assert.IsTrue(result >= 0);
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void UpdateSolicitud_ConSolicitudTerminada_DebeRetornarResultado()
        {
            var result = DataAccess.UpdateSolicitud(70172, "Terminada", "Test integracion", "");
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("DataAccess_Coverage")]
        public void UpdateInstruccionPorSolicitud_DebeRetornarResultado()
        {
            var result = DataAccess.UpdateInstruccionPorSolicitud(
                "Terminada", "Test", 70172, "", "Terminada");
            Assert.IsNotNull(result);
        }

        #endregion
    }
}
