using System;
using System.Configuration;

namespace Classes.Configuracions
{
    public static class Configuracions
    {
        private static readonly string _hostIdentificadores = ConfigurationManager.AppSettings["HostIdentificadores"];
        private static readonly string _keyIdentificadores = ConfigurationManager.AppSettings["KeyIdentificadores"];
        private static readonly string _secretIdentificadores = ConfigurationManager.AppSettings["SecretIdentificadores"];
        private static readonly string _keyIdentificadoresTecmilenio = ConfigurationManager.AppSettings["KeyIdentificadoresTecmilenio"];
        private static readonly string _hostIdentificadoresTecmilenio = ConfigurationManager.AppSettings["HostIdentificadoresTecmilenio"];
        private static readonly string _secretIdentificadoresTecmilenio = ConfigurationManager.AppSettings["SecretIdentificadoresTecmilenio"];
        private static readonly string _hostCorreos = ConfigurationManager.AppSettings["HostCorreos"];
        private static readonly string _opExitosa = "OP_EXITOSA";
        private static readonly string _sisCourseId = "sis_course_id:";
        private static readonly string _courseId = ":course_id";
        private static readonly string _userId = ":user_id";
        private static Token.Token _token = new Token.Token();
        private static readonly string _createFacultyEnrollment = "CreateFacultyEnrollment";
        private static readonly string _authorize = "Authorize";

        public static readonly string _mailFrom = ConfigurationManager.AppSettings["MailFrom"];
        public static readonly string _mailMigracion = ConfigurationManager.AppSettings["MailMigracion"];
        public static readonly string _pathArchivosGenerados = ConfigurationManager.AppSettings["PathArchivosGenerados"];
        public static readonly string _hostNameCanvas = ConfigurationManager.AppSettings["HostNameCanvas"];
        public static readonly string _tokenString = ConfigurationManager.AppSettings["Token"];

        public static readonly int _intervalo = Convert.ToInt32(ConfigurationManager.AppSettings["Intervalo"]);

        private static readonly string _invalidAction = "Invalid action";
        private static readonly string _error = "Error";
        private static readonly string _procesaSolicitud = "ProcesaSolicitud";
        private static readonly string _validacion = "Validacion";
        private static readonly string _terminada = "Terminada";
        private static readonly string _archivo = "Archivo";
        private static readonly string _generaArchivoCSV = "GeneraArchivoCSV";
        private static readonly string _generaArchivoTXT = "GeneraArchivoTXT";
        private static readonly string _usernameInvalido = "UsernameInvalido";
        private static readonly string _procesaCopiasCanvas = "ProcesaCopiasCanvas";
        private static readonly string _copiaNoProcesada = "CopiaNoProcesada";
        private static readonly string _instruccion = "La instrucción se procesó exitosamente";
        private static readonly string _instruccionValida = "La instrucción es válida y será enviada a procesar";
        private static readonly string _htmlBodyHabilitacion = "<p>Habilitación de Tecnologías de Información</br>Tecnológico de Monterrey</p>";
        private static readonly string _htmlBody = "<html><head><meta http-equiv=\"Content-Type\" content=\"text/html; charset=iso-8859-1\"/><style type=\"text/css\">p,table{font-family: Arial, Helvetica, sans-serif; font-size: 10pt; color: #000000;}li{font-family: Arial, Helvetica, sans-serif; font-size: 10pt; color: #000000;}</style></head><body>";

        private static readonly string _errorCicloArchivos = "Error durante el ciclo para generar archivos";
        private static readonly string _run = "Run";
        private static readonly string[] _tipos = { "", "A", "B", "C" };
        private static readonly string _errorProcesarsolicitudes = $"Error al procesar solicitudes tipo ";
        private static readonly string _noEncontraronSolicitudes = $"No se encontraron solicitudes ";
        private static readonly string _porGenerar = $" por generar";
        private static readonly string _tipoString = $"tipo ";
        private static readonly string _iniciaProcesoArchivo = "Inicia el proceso de generación de archivos de solicitudes";
        private static readonly string _finProcesoArchivo = "Finaliza el proceso de generación de archivos de solicitudes";
        private static readonly string _errorProcesoArchivo = "Error en el proceso de generación de archivos de solicitudes";
        private static readonly string _errorProcesarSolicitud = "Error al procesar la solicitud";
        private static readonly string _instruccionProcedadaConExito = "La instrucción se procesó exitosamente (la eliminación de la unificación se verá reflejada en la siguiente corrida de inscripciones)";
        private static readonly string _instruccionProcedadaConExitoCorreo = "La instrucción se procesó exitosamente (el seguimiento de la migración se llevará por correo)";
        private static readonly string _errorCorreoMigracion = $"Error al enviar el correo de migración de recursos de la solicitud ";
        private static readonly string _solicitudMigracion = $"Solicitud de migración de recursos ";
        private static readonly string _instruccionProcedadaConExitoUnificacion = "La instrucción se procesó exitosamente (la unificación se verá reflejada en la siguiente corrida de inscripciones)";
        private static readonly string _errorGuardarUnificacion = $"Error al guardar la unificación de la solicitud ";
        private static readonly string _archivoGenerado = "Archivo generado exitosamente";
        private static readonly string _errorActualizarEstatus = $"Error al actualizar el estatus de las instrucciones de la solicitud ";
        private static readonly string _archivoNoSoportado = $"Tipo de archivo no soportado: ";
        private static readonly string _plataformaNoSoportado = $"Plataforma no soportada: ";
        private static readonly string _cambioEstatus = $"Cambio de estatus de la solicitud ";
        private static readonly string _errorCorreoCambioEstatus = $"Error al enviar el correo de cambio de estatus de la solicitud ";
        private static readonly string _enviarNotificacion = "EnviarNotificacion";
        private static readonly string _errorEnviarNotificacion = $"Error al enviar la notificación de la solicitud ";
        private static readonly string _plataformaInvalida = "Plataforma inválida";
        private static readonly string _tipoSolicitudInvalida = "Tipo de solicitud inválido.";
        private static readonly string _generaArchivoXml = "GeneraArchivoXML";
        private static readonly string _generaArchivoTipoBxml = "GeneraArchivoTipoBXML";


        public static string HostIdentificadores => _hostIdentificadores;
        public static string KeyIdentificadores => _keyIdentificadores;
        public static string SecretIdentificadores => _secretIdentificadores;
        public static string KeyIdentificadoresTecmilenio => _keyIdentificadoresTecmilenio;
        public static string HostIdentificadoresTecmilenio => _hostIdentificadoresTecmilenio;
        public static string SecretIdentificadoresTecmilenio => _secretIdentificadoresTecmilenio;
        public static string HostCorreos => _hostCorreos;
        public static string OpExitosa => _opExitosa;
        public static string SisCourseId => _sisCourseId;
        public static string CourseId => _courseId;
        public static string UserId => _userId;
        public static Token.Token Token => _token;
        public static string CreateFacultyEnrollment => _createFacultyEnrollment;
        public static string Authorize => _authorize;
        public static string MailFrom => _mailFrom;
        public static string MailMigracion => _mailMigracion;
        public static string PathArchivosGenerados => _pathArchivosGenerados;
        public static string HostNameCanvas => _hostNameCanvas;
        public static string TokenString => _tokenString;
        public static int Intervalo => _intervalo;


        public static string InvalidAction => _invalidAction;
        public static string Error => _error;
        public static string ProcesaSolicitud => _procesaSolicitud;
        public static string Validacion => _validacion;
        public static string Terminada => _terminada;
        public static string Archivo => _archivo;
        public static string GeneraArchivoCSV => _generaArchivoCSV;
        public static string GeneraArchivoTXT => _generaArchivoTXT;
        public static string UsernameInvalido => _usernameInvalido;
        public static string ProcesaCopiasCanvas => _procesaCopiasCanvas;
        public static string CopiaNoProcesada => _copiaNoProcesada;
        public static string Instruccion => _instruccion;
        public static string InstruccionValida => _instruccionValida;
        public static string HtmlBodyHabilitacion => _htmlBodyHabilitacion;
        public static string HtmlBody => _htmlBody;

        public static string ErrorCicloArchivos => _errorCicloArchivos;
        public static string Run => _run;
        public static string[] Tipos => _tipos;
        public static string ErrorProcesarsolicitudes => _errorProcesarsolicitudes;
        public static string NoEncontraronSolicitudes => _noEncontraronSolicitudes;
        public static string PorGenerar => _porGenerar;
        public static string TipoString => _tipoString;
        public static string IniciaProcesoArchivo => _iniciaProcesoArchivo;
        public static string FinProcesoArchivo => _finProcesoArchivo;
        public static string ErrorProcesoArchivo => _errorProcesoArchivo;
        public static string ErrorProcesarSolicitud => _errorProcesarSolicitud;
        public static string InstruccionProcedadaConExito => _instruccionProcedadaConExito;
        public static string InstruccionProcedadaConExitoCorreo => _instruccionProcedadaConExitoCorreo;
        public static string ErrorCorreoMigracion => _errorCorreoMigracion;
        public static string SolicitudMigracion => _solicitudMigracion;
        public static string InstruccionProcedadaConExitoUnificacion => _instruccionProcedadaConExitoUnificacion;
        public static string ErrorGuardarUnificacion => _errorGuardarUnificacion;
        public static string ArchivoGenerado => _archivoGenerado;
        public static string ErrorActualizarEstatus => _errorActualizarEstatus;
        public static string ArchivoNoSoportado => _archivoNoSoportado;
        public static string PlataformaNoSoportado => _plataformaNoSoportado;
        public static string CambioEstatus => _cambioEstatus;
        public static string ErrorCorreoCambioEstatus => _errorCorreoCambioEstatus;
        public static string EnviarNotificacion => _enviarNotificacion;
        public static string ErrorEnviarNotificacion => _errorEnviarNotificacion;
        public static string PlataformaInvalida => _plataformaInvalida;
        public static string TipoSolicitudInvalida => _tipoSolicitudInvalida;
        public static string GeneraArchivoXml => _generaArchivoXml;
        public static string GeneraArchivoTipoBxml => _generaArchivoTipoBxml;
    }
}
