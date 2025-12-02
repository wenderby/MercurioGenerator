namespace Solicitud
{
    public class Solicitud
    {
        public int IdSolicitud { get; set; }
        public int IdTipoSolicitud { get; set; }
        public int IdTipoCopia { get; set; }
        public int IdUsuario { get; set; }
        public int IdCampus { get; set; }
        public string ArchivoOriginal { get; set; }
        public string ArchivoFinal { get; set; }
        public int Notificacion { get; set; }
        public string Guid { get; set; }
        public int IdEstatus { get; set; }
        public string Observaciones { get; set; }
        public int IdTipoError { get; set; }
        public string FechaCreacion { get; set; }
        public string FechaCambio { get; set; }
        public string RutaArchivo { get; set; }
        public string Correo { get; set; }
        public string Funcion { get; set; }
        public int IdTipoRecurso { get; set; }
        public string TipoRecurso { get; set; }
        public string TipoSolicitud { get; set; }
        public string Instrucciones { get; set; }
        public int IdPlataforma { get; set; }
    }
}