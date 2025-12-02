using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Collections.Generic;
using MercurioGenerator.Classes;
using Solicitud;
using Instruccion;

namespace Classes.DataAccess
{
    public static class DataAccess
    {

        public static T GetValueOrDefault<T>(this SqlDataReader reader, int columnIndex, T defaultValue = default)
        {
            return !reader.IsDBNull(columnIndex) ? (T)reader.GetValue(columnIndex) : defaultValue;
        }

        public static Solicitud.Solicitud GetDatosSolicitud(int idSolicitud)
        {
            Solicitud.Solicitud solicitud = new Solicitud.Solicitud();
            SqlConnection connection = DatabaseHelper.GetConnection();
            try
            {
                SqlCommand command = new SqlCommand("LIST_DATOS_SOLICITUD", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                AddParameterIfNotZero(command, "idSolicitud", idSolicitud, 0, SqlDbType.Int);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    solicitud.IdSolicitud = idSolicitud; // Si no está en las columnas del lector
                    reader.PopulateSolicitud(solicitud);
                }


                reader.Close();
                command.Dispose();

                return solicitud;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al obtener los datos de la solicitud {idSolicitud}", "GetDatosSolicitud", ex);
                return solicitud;
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public static Decimal GetPIDM(string username)
        {
            Decimal pidm = 0;
            SqlConnection connection = DatabaseHelper.GetConnection();
            try
            {
                SqlCommand command = new SqlCommand("GET_PIDM", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                AddParameterIfNotNull(command, "username", username, SqlDbType.VarChar, 50);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    pidm = (!reader.IsDBNull(0) ? reader.GetDecimal(0) : 0);
                }

                reader.Close();
                command.Dispose();

                return pidm;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al obtener el PIDM de la cuenta {username}", "GetPIDM", ex);
                return pidm;
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public static ArrayList GetSolicitudesPorGenerar(string tipo)
        {
            ArrayList lista = new ArrayList();
            SqlConnection connection = DatabaseHelper.GetConnection();
            try
            {
                SqlCommand command = new SqlCommand("LIST_SOLICITUDES_POR_GENERAR", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                AddParameterLengthValidate(command, "tipo", tipo, 1, SqlDbType.VarChar, 1);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var solicitud = reader.PopulateSolicitud();
                    lista.Add(solicitud);
                }

                reader.Close();
                command.Dispose();

                return lista;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al obtener las solicitudes tipo {tipo} por generar", "GetSolicitudesPorGenerar", ex);
                return lista;
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public static ArrayList GetInstruccionesPorSolicitud(int idSolicitud, string claveEstatus)
        {
            ArrayList lista = new ArrayList();
            SqlConnection connection = DatabaseHelper.GetConnection();
            try
            {
                SqlCommand command = new SqlCommand("LIST_INSTRUCCIONES_POR_SOLICITUD", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                AddParameterIfNotZero(command, "idSolicitud", idSolicitud, 0, SqlDbType.Int);

                AddParameterIfNotNull(command, "claveEstatus", claveEstatus, SqlDbType.VarChar, 50);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Instruccion.Instruccion instruccion = new Instruccion.Instruccion
                    {
                        IdInstruccion = reader.GetValueOrDefault(0, 0),
                        IdSolicitud = reader.GetValueOrDefault(1, 0),
                        Linea = reader.GetValueOrDefault(2, 0),
                        Parametro01 = reader.GetValueOrDefault(3, ""),
                        Parametro02 = reader.GetValueOrDefault(4, ""),
                        Parametro03 = reader.GetValueOrDefault(5, ""),
                        Parametro04 = reader.GetValueOrDefault(6, ""),
                        Parametro05 = reader.GetValueOrDefault(7, ""),
                        Parametro06 = reader.GetValueOrDefault(8, ""),
                        Parametro07 = reader.GetValueOrDefault(9, ""),
                        Parametro08 = reader.GetValueOrDefault(10, ""),
                        Parametro09 = reader.GetValueOrDefault(11, ""),
                        Parametro10 = reader.GetValueOrDefault(12, ""),
                        Parametro11 = reader.GetValueOrDefault(13, ""),
                        Parametro12 = reader.GetValueOrDefault(14, ""),
                        Parametro13 = reader.GetValueOrDefault(15, ""),
                        Parametro14 = reader.GetValueOrDefault(16, "")
                    };
                    lista.Add(instruccion);
                }

                reader.Close();
                command.Dispose();

                return lista;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al obtener las instrucciones de la solicitud {idSolicitud} con estatus {claveEstatus}", "GetInstruccionesPorSolicitud", ex);
                return lista;
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public static ArrayList GetBlueprintsPorSolicitud(int idSolicitud, string claveEstatus)
        {
            ArrayList lista = new ArrayList();
            SqlConnection connection = DatabaseHelper.GetConnection();
            try
            {
                SqlCommand command = new SqlCommand("LIST_BLUEPRINTS_POR_SOLICITUD", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                AddParameterIfNotZero(command, "idSolicitud", idSolicitud, 0, SqlDbType.Int);

                AddParameterValidateless(command, "claveEstatus", claveEstatus, SqlDbType.VarChar, 50);



                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add((!reader.IsDBNull(0) ? reader.GetString(0) : ""));
                }

                reader.Close();
                command.Dispose();

                return lista;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al obtener los blueprints de la solicitud {idSolicitud} con estatus {claveEstatus}", "GetBlueprintsPorSolicitud", ex);
                return new ArrayList();
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public static string UpdateInstruccion(Instruccion.Instruccion instruccion)
        {
            string resultado = "";
            SqlConnection connection = DatabaseHelper.GetConnection();
            try
            {
                SqlCommand command = new SqlCommand("PROC_CAMBIA_INSTRUCCION", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                AddParameterIfNotZero(command, "idInstruccion", instruccion.IdInstruccion, 0, SqlDbType.Int);

                AddParameterValidateless(command, "claveEstatus", instruccion.ClaveEstatus, SqlDbType.VarChar, 50);

                AddParameterValidateless(command, "observaciones", instruccion.Observaciones, SqlDbType.VarChar, 8000);

                AddParameterIfNotNull(command, "claveTipoError", instruccion.ClaveTipoError, SqlDbType.VarChar, 50);

                AddParameterIfNotNull(command, "archivo", instruccion.Archivo, SqlDbType.VarChar, 256);

                string errorM = $"Error al actualizar la instrucción {instruccion.IdInstruccion} - {resultado}";

                return EjecutarComando(command, errorM, "UpdateInstruccion");

            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, "Error al actualizar la instrucción " + instruccion.IdInstruccion, "UpdateInstruccion", ex);
                return ex.Message;
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public static string UpdateInstruccionPorSolicitud(string claveEstatus, string observaciones, int idSolicitud, string claveTipoError, string claveEstatusActual)
        {
            string resultado = "";
            SqlConnection connection = DatabaseHelper.GetConnection();
            try
            {
                SqlCommand command = new SqlCommand("PROC_CAMBIA_INSTRUCCION_POR_SOLICITUD", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                AddParameterValidateless(command, "claveEstatus", claveEstatus, SqlDbType.VarChar, 50);

                AddParameterValidateless(command, "observaciones", observaciones, SqlDbType.VarChar, 8000);

                AddParameterIfNotZero(command, "idSolicitud", idSolicitud, 0, SqlDbType.Int);

                AddParameterValidateless(command, "claveEstatusActual", claveEstatusActual, SqlDbType.VarChar, 50);

                AddParameterIfNotNull(command, "claveTipoError", claveTipoError, SqlDbType.VarChar, 50);

                string errorM = $"Error al actualizar las instrucciones de la solicitud {idSolicitud} - {resultado}";

                return EjecutarComando(command, errorM, "UpdateInstruccionPorSolicitud");
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar las instrucciones de la solicitud {idSolicitud}", "UpdateInstruccionPorSolicitud", ex);
                return ex.Message;
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public static string UpdateInstruccionPorBlueprint(string claveEstatus, string observaciones, int idSolicitud, string claveTipoError, string claveEstatusActual, string blueprint)
        {
            string resultado = "";
            SqlConnection connection = DatabaseHelper.GetConnection();
            try
            {
                SqlCommand command = new SqlCommand("PROC_CAMBIA_INSTRUCCION_POR_BLUEPRINT", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                AddParameterValidateless(command, "claveEstatus", claveEstatus, SqlDbType.VarChar, 50);

                AddParameterValidateless(command, "claveEstatusActual", claveEstatusActual, SqlDbType.VarChar, 50);

                AddParameterValidateless(command, "observaciones", observaciones, SqlDbType.VarChar, 8000);

                AddParameterValidateless(command, "blueprint", blueprint, SqlDbType.VarChar, 50);

                AddParameterIfNotZero(command, "idSolicitud", idSolicitud, 0, SqlDbType.Int);

                AddParameterIfNotNull(command, "claveTipoError", claveTipoError, SqlDbType.VarChar, 50);

                string errorM = $"Error al actualizar las instrucciones de la solicitud {idSolicitud} - {resultado}";

                return EjecutarComando(command, errorM, "UpdateInstruccionPorBlueprint");
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar las instrucciones de la solicitud {idSolicitud}", "UpdateInstruccionPorBlueprint", ex);
                return ex.Message;
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public static string EjecutarComando(SqlCommand command, string mensajeError, string metodo)
        {
            string resultado = string.Empty; try
            {
                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    resultado = (!reader.IsDBNull(0) ? reader.GetString(0) : "");
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, mensajeError, metodo, null);
            }
            finally
            {
                if (command.Connection.State == System.Data.ConnectionState.Open)
                {
                    command.Connection.Close();
                }
                command.Dispose();
            }
            if (resultado != Configuracions.Configuracions.OpExitosa)
            {
                LogHelper.LogError(string.Empty, string.Empty, mensajeError, metodo, null);
            }
            return resultado;
        }

        public static string UpdateSolicitud(int idSolicitud, string claveEstatus, string observaciones, string claveTipoError)
        {
            string resultado = "";
            SqlConnection connection = DatabaseHelper.GetConnection();
            try
            {
                SqlCommand command = new SqlCommand("PROC_CAMBIA_SOLICITUD", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                AddParameterIfNotZero(command, "idSolicitud", idSolicitud, 0, SqlDbType.Int);

                AddParameterValidateless(command, "claveEstatus", claveEstatus, SqlDbType.VarChar, 50);

                AddParameterValidateless(command, "observaciones", observaciones, SqlDbType.VarChar, 8000);

                string errorM = $"Error al cambiar el estatus de la solicitud {idSolicitud} - {resultado}";

                return EjecutarComando(command, errorM, "UpdateSolicitud");
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, "Error al cambiar el estatus de la solicitud " + idSolicitud, "UpdateSolicitud", ex);
                return ex.Message;
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public static string SaveUnificaciones(List<Unificacion.Unificacion> unificaciones, int idPlataforma)
        {
            string resultado = "";
            SqlConnection connection = DatabaseHelper.GetConnection();
            try
            {
                SqlCommand command = new SqlCommand("PROC_AGREGA_UNIFICACION", connection)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 1800
                };

                Unificacion.UnificacionCollection coleccion = new Unificacion.UnificacionCollection();
                for (int i = 0; i < unificaciones.Count; i++)
                {
                    coleccion.Add(unificaciones[i]);
                }

                command.Parameters.Add(new SqlParameter("unificaciones", SqlDbType.Structured)
                {
                    Direction = ParameterDirection.Input,
                    Value = coleccion
                });

                AddParameterIfNotZero(command, "idPlataforma", idPlataforma, 0, SqlDbType.Int);

                if (connection.State == ConnectionState.Closed)
                    connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    resultado = (!reader.IsDBNull(0) ? reader.GetString(0) : "");
                }

                reader.Close();

                command.Dispose();

                return resultado;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al guardar las unificaciones de la plataforma {idPlataforma}", "SaveUnificaciones", ex);
                resultado = ex.Message;

                return resultado;
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public static void AddParameterIfNotNull(SqlCommand command, string paramName, string paramValue, SqlDbType sqlDbType, int size)
        {
            if (!string.IsNullOrWhiteSpace(paramValue))
            {
                command.Parameters.Add(new SqlParameter(paramName, sqlDbType, size)
                {
                    Direction = ParameterDirection.Input,
                    Value = paramValue
                });
            }
        }

        public static void AddParameterIfNotZero(SqlCommand command, string paramName, int paramValue, int validate, SqlDbType sqlDbType)
        {
            if (paramValue > validate)
            {
                command.Parameters.Add(new SqlParameter(paramName, sqlDbType)
                {
                    Direction = ParameterDirection.Input,
                    Value = paramValue
                });
            }
        }

        public static void AddParameterLengthValidate(SqlCommand command, string paramName, string paramValue, int validate, SqlDbType sqlDbType, int size)
        {
            if (paramValue.Length > validate)
            {
                command.Parameters.Add(new SqlParameter(paramName, sqlDbType, size)
                {
                    Direction = ParameterDirection.Input,
                    Value = paramValue
                });
            }
        }

        public static void AddParameterValidateless(SqlCommand command, string paramName, string paramValue, SqlDbType sqlDbType, int size)
        {
            command.Parameters.Add(new SqlParameter(paramName, sqlDbType, size)
            {
                Direction = ParameterDirection.Input,
                Value = paramValue
            });
        }
    }
}