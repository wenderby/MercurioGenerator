using System.Data;
using Microsoft.SqlServer.Server;
using System.Collections.Generic;

namespace Unificacion
{
    public class Unificacion
    {
        public string CursoUnificar { get; set; }
        public string CursoDestino { get; set; }
        public int IdUsuario { get; set; }
    }

    public class UnificacionCollection : List<Unificacion>, IEnumerable<SqlDataRecord>
    {
        IEnumerator<SqlDataRecord> IEnumerable<SqlDataRecord>.GetEnumerator()
        {
            foreach (Unificacion unificacion in this)
            {
                SqlDataRecord record = new SqlDataRecord(
                    new SqlMetaData("CURSO_UNIFICAR", SqlDbType.VarChar, 100),
                    new SqlMetaData("CURSO_DESTINO", SqlDbType.VarChar, 100),
                    new SqlMetaData("ID_USUARIO", SqlDbType.Int));

                record.SetString(0, unificacion.CursoUnificar ?? "");
                record.SetString(1, unificacion.CursoDestino ?? "");
                record.SetInt32(2, unificacion.IdUsuario);

                yield return record;
            }
        }
    }
}