using System.Data.SqlClient;

namespace MercurioGenerator.Classes
{
    public static class SqlDataReaderExtensions
    {
        public static T GetValueOrDefault<T>(this SqlDataReader reader, int columnIndex, T defaultValue)
        {
            if (!reader.IsDBNull(columnIndex))
                return (T)reader.GetValue(columnIndex);

            return defaultValue;
        }

        public static void PopulateSolicitud(this SqlDataReader reader, Solicitud.Solicitud solicitud)
        {
            solicitud.IdSolicitud = reader.GetValueOrDefault(0, 0);
            solicitud.Notificacion = reader.GetValueOrDefault(1, 0);
            solicitud.Correo = reader.GetValueOrDefault(2, "");
            solicitud.TipoSolicitud = reader.GetValueOrDefault(3, "");
            solicitud.Instrucciones = reader.GetValueOrDefault(4, "");
            solicitud.IdTipoSolicitud = reader.GetValueOrDefault(5, 0);
            solicitud.IdPlataforma = reader.GetValueOrDefault(6, 0);
        }

        public static Solicitud.Solicitud PopulateSolicitud(this SqlDataReader reader)
        {
            return new Solicitud.Solicitud
            {
                IdSolicitud = reader.GetValueOrDefault(0, 0),
                IdTipoSolicitud = reader.GetValueOrDefault(1, 0),
                IdUsuario = reader.GetValueOrDefault(2, 0),
                ArchivoOriginal = reader.GetValueOrDefault(3, ""),
                ArchivoFinal = reader.GetValueOrDefault(4, ""),
                Correo = reader.GetValueOrDefault(7, ""),
                Notificacion = reader.GetValueOrDefault(9, 0),
                Funcion = reader.GetValueOrDefault(10, ""),
                IdTipoRecurso = reader.GetValueOrDefault(11, 0),
                TipoRecurso = reader.GetValueOrDefault(12, ""),
                IdPlataforma = reader.GetValueOrDefault(13, 0),
                IdTipoCopia = reader.GetValueOrDefault(14, 0)
            };
        }
    }
}
