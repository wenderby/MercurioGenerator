using System;
using System.Threading;
using System.Configuration;
using System.Collections;
using System.IO;
using System.Text;
using System.Xml;
using System.Linq;
using System.Collections.Generic;
using Classes.DataAccess;
using Classes.Utilities;
using Classes.Canvas;
using Classes.Mdm;
using Classes.Banner;
using Classes.Elumen;
using System.Threading.Tasks;
using Classes.Configuracions;
using MercurioGenerator.Classes;
using Instruccion;
using Resultado;
using Solicitud;

namespace MercurioGenerator
{
    public class Generator
    {
        private bool Procesa;

        public Generator()
        {

        }

        public void Control(bool procesa)
        {
            Procesa = procesa;
        }

        public void Run()
        {
            try
            {
                while (Procesa)
                {
                    try
                    {
                        ProcesarTodosLosTipos();
                        // Pausa para evitar sobrecarga del procesador
                        int intervalo = Configuracions._intervalo;
                        Thread.Sleep(intervalo);
                    }
                    catch (Exception cicloEx)
                    {
                        LogHelper.LogError(string.Empty, string.Empty, Configuracions.ErrorCicloArchivos, Configuracions.Run, cicloEx);
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, Configuracions.Error, Configuracions.Run, ex);
            }
        }

        private static void ProcesarTodosLosTipos()
        {
            foreach (string tipo in Configuracions.Tipos)
            {
                EjecutarConManejoErrores(() => ProcesarSolicitudesPorTipo(tipo),
                    Configuracions.ErrorProcesarsolicitudes + tipo);
            }
        }

        private static void ProcesarSolicitudesPorTipo(string tipoSolicitud)
        {
            List<Solicitud.Solicitud> solicitudes = DataAccess.GetSolicitudesPorGenerar(tipoSolicitud)
                                                              ?.Cast<Solicitud.Solicitud>().ToList();

            if (GeneralHelper.EvaluaDato(solicitudes))
            {
                ProcesarSolicitudes(solicitudes, tipoSolicitud);
            }
            else
            {
                LogHelper.LogError(string.Empty, string.Empty, Configuracions.NoEncontraronSolicitudes + (string.IsNullOrEmpty(tipoSolicitud) ? "" : Configuracions.TipoString + tipoSolicitud) + Configuracions.PorGenerar, Configuracions.Run);
            }
        }

        private static void ProcesarSolicitudes(List<Solicitud.Solicitud> solicitudes, string tipo)
        {
            EjecutarConManejoErrores(() =>
            {
                LogHelper.LogError(string.Empty, string.Empty, Configuracions.IniciaProcesoArchivo, Configuracions.ProcesaSolicitud);
                solicitudes.ForEach(solicitud => ProcesarSolicitudIndividual(solicitud, tipo));
                LogHelper.LogError(string.Empty, string.Empty, Configuracions.FinProcesoArchivo, Configuracions.ProcesaSolicitud);
            }, Configuracions.ErrorProcesoArchivo);
        }

        private static void ProcesarSolicitudIndividual(Solicitud.Solicitud solicitud, string tipo)
        {
            EjecutarConManejoErrores(() => ProcesarPorTipoSolicitud(solicitud, tipo).Wait(),
                Configuracions.ErrorProcesarSolicitud + solicitud.IdSolicitud);
        }

        private static void EjecutarConManejoErrores(Action accion, string mensajeError)
        {
            try
            {
                accion();
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, mensajeError, Configuracions.ProcesaSolicitud, ex);
            }
        }

        private async static Task ProcesarPorTipoSolicitud(Solicitud.Solicitud solicitud, string tipo)
        {
            if (!TryProcesarPorTipo(solicitud, tipo))
            {
                await ProcesarDefault(solicitud, tipo);
            }
        }

        private static bool TryProcesarPorTipo(Solicitud.Solicitud solicitud, string tipo)
        {
            var tipoSolicitudProcessors = new Dictionary<int, Action<Solicitud.Solicitud, string>>
                {
                    { 5, ProcesarTipo5 },
                    { 18, (sol, _) => ProcesarTipo18(sol) }
                    //Si en el futuro se agrega un nuevo tipo de solicitud, se añade una entrada al diccionario
                    //{ 20, (sol, tipo) => ProcesarTipo20(sol, tipo) } 
                };

            if (tipoSolicitudProcessors.TryGetValue(solicitud.IdTipoSolicitud, out var procesador))
            {
                procesador(solicitud, tipo);
                return true;
            }

            return false;
        }

        private static void ProcesarTipo5(Solicitud.Solicitud solicitud, string tipo)
        {
            var instrucciones = DataAccess.GetInstruccionesPorSolicitud(solicitud.IdSolicitud, Configuracions.Validacion);

            if (instrucciones.Count == 0) return;

            if (tipo == Configuracions.Tipos[2])
            {
                ProcesarTipoB(solicitud);
            }
            else if (tipo == Configuracions.Tipos[1] || tipo == Configuracions.Tipos[3])
            {
                ProcesarTiposAC(solicitud, instrucciones);
            }
        }

        private static void ProcesarTipoB(Solicitud.Solicitud solicitud)
        {
            ActualizarEstatusInstrucciones(
                solicitud,
                Configuracions.InstruccionProcedadaConExito,
                Configuracions.Terminada
            );
        }

        private static void ProcesarTiposAC(Solicitud.Solicitud solicitud, ArrayList instrucciones)
        {
            GuardarUnificaciones(solicitud, instrucciones);
        }

        private static void ProcesarTipo18(Solicitud.Solicitud solicitud)
        {
            var instrucciones = DataAccess.GetInstruccionesPorSolicitud(solicitud.IdSolicitud, Configuracions.Validacion);

            if (instrucciones.Count == 0) return;

            ProcesarInstruccionesMigracion(solicitud, instrucciones);
        }

        private static void ProcesarInstruccionesMigracion(Solicitud.Solicitud solicitud, ArrayList instrucciones)
        {
            var emailBody = GenerarCuerpoCorreoMigracion(solicitud, instrucciones);

            if (EnviarCorreoMigracion(solicitud, emailBody))
            {
                ActualizarEstatusInstrucciones(
                    solicitud,
                    Configuracions.InstruccionProcedadaConExitoCorreo,
                    Configuracions.Terminada
                );
            }
            else
            {
                LogHelper.LogError(string.Empty, string.Empty,
                    $"{Configuracions.ErrorCorreoMigracion} {solicitud.IdSolicitud}",
                    Configuracions.ProcesaSolicitud,
                    null
                );
            }
        }

        private static bool EnviarCorreoMigracion(Solicitud.Solicitud solicitud, string emailBody)
        {
            return Utilities.SendMail(
                Configuracions.MailFrom,
                $"{Configuracions.MailMigracion},{solicitud.Correo}",
                $"{Configuracions.SolicitudMigracion} ({solicitud.IdSolicitud})",
                emailBody
            );
        }

        private static void GuardarUnificaciones(Solicitud.Solicitud solicitud, ArrayList instrucciones)
        {
            var unificaciones = instrucciones.Cast<Instruccion.Instruccion>()
                .Select(instr => new Unificacion.Unificacion
                {
                    CursoUnificar = instr.Parametro02,
                    CursoDestino = instr.Parametro01,
                    IdUsuario = solicitud.IdUsuario
                }).ToList();

            string resultado = DataAccess.SaveUnificaciones(unificaciones, solicitud.IdPlataforma);

            if (resultado == Configuracions.OpExitosa)
            {
                ActualizarEstatusInstrucciones(solicitud, Configuracions.InstruccionProcedadaConExitoUnificacion, Configuracions.Terminada);
            }
            else
            {
                LogHelper.LogError(string.Empty, string.Empty, $"{Configuracions.ErrorGuardarUnificacion} {solicitud.IdSolicitud} - {resultado}", Configuracions.ProcesaSolicitud, null);
            }
        }

        private static async Task ProcesarDefault(Solicitud.Solicitud solicitud, string tipo)
        {
            var nombreArchivo = GenerarNombreArchivo(solicitud);
            bool archivoGenerado = await ProcesarArchivoPorTipoAsync(solicitud, tipo, nombreArchivo);

            if (archivoGenerado)
            {
                ActualizarEstatusInstrucciones(
                    solicitud,
                    Configuracions.ArchivoGenerado,
                    Configuracions.Archivo
                );
            }
        }

        private static async Task<bool> ProcesarArchivoPorTipoAsync(Solicitud.Solicitud solicitud, string tipo, string nombreArchivo)
        {
            switch (tipo)
            {
                case "B":
                case "C":
                    return await GenerarArchivoPorTipoAsync(tipo, solicitud, nombreArchivo);
                default:
                    return await GenerarArchivoPorTipoDefaultAsync(solicitud, nombreArchivo);
            }
        }

        private static string GenerarCuerpoCorreoMigracion(Solicitud.Solicitud solicitud, ArrayList instrucciones)
        {
            var bodyBuilder = new StringBuilder();
            bodyBuilder.Append(Configuracions.HtmlBody);
            bodyBuilder.Append("<p>Se solicita migrar los siguientes recursos:</p><table border=\"1\" cellpadding=\"5\">");
            bodyBuilder.Append("<tr><td><b>Instrucción</b></td><td><b>Tipo de recurso</b></td><td><b>Clave del origen</b></td></tr>");

            foreach (Instruccion.Instruccion instruccion in instrucciones)
            {
                bodyBuilder.Append($"<tr><td>{instruccion.IdInstruccion}</td><td>{solicitud.TipoRecurso}</td><td>{instruccion.Parametro01}</td></tr>");
            }

            bodyBuilder.Append($"</table><p>Favor de dar seguimiento incluyendo al solicitante ({solicitud.Correo}).</p>");
            bodyBuilder.Append(Configuracions.HtmlBodyHabilitacion);

            return bodyBuilder.ToString();
        }

        private static string GenerarNombreArchivo(Solicitud.Solicitud solicitud)
        {
            return $"{Path.GetFileNameWithoutExtension(solicitud.ArchivoFinal)}_{DateTime.Now:yyyyMMddHHmmss}_VALIDO_{(string.IsNullOrEmpty(solicitud.ArchivoOriginal) ? "INDIVIDUAL" : Path.GetFileNameWithoutExtension(solicitud.ArchivoOriginal))}{Path.GetExtension(solicitud.ArchivoFinal)}";
        }

        private static void ActualizarEstatusInstrucciones(Solicitud.Solicitud solicitud, string mensaje, string estatus)
        {
            string resultado = DataAccess.UpdateInstruccionPorSolicitud(estatus, mensaje, solicitud.IdSolicitud, "", Configuracions.Validacion);

            if (resultado != Configuracions.OpExitosa)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"{Configuracions.ErrorActualizarEstatus} {solicitud.IdSolicitud} - {resultado}", Configuracions.ProcesaSolicitud, null);
            }

            resultado = DataAccess.UpdateSolicitud(solicitud.IdSolicitud, estatus, mensaje, "");

            if (resultado != Configuracions.OpExitosa)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"{Configuracions.ErrorActualizarEstatus} {solicitud.IdSolicitud} - {resultado}", Configuracions.ProcesaSolicitud, null);
            }
        }

        private static async Task<bool> GenerarArchivoPorTipoAsync(string tipo, Solicitud.Solicitud solicitud, string nombreArchivo)
        {
            bool archivoGenerado = false;

            switch (tipo)
            {
                case "B":
                case "C":
                    archivoGenerado = await GenerarArchivoPorTipoGeneralAsync(solicitud, nombreArchivo, tipo);
                    break;
                default:
                    LogHelper.LogError(string.Empty, string.Empty, $"{Configuracions.ArchivoNoSoportado} {tipo}", Configuracions.ProcesaSolicitud, null);
                    break;
            }

            return archivoGenerado;
        }

        private static async Task<bool> GenerarArchivoPorTipoDefaultAsync(Solicitud.Solicitud solicitud, string nombreArchivo)
        {
            bool archivoGenerado = false;

            switch (solicitud.IdPlataforma)
            {
                case 1:
                    archivoGenerado = await GeneraArchivoTXT(solicitud, nombreArchivo, GetPathArchivosGeneradosVariable());
                    break;
                case 3:
                case 6:
                case 9:
                    if (solicitud.IdTipoSolicitud == 2)
                    {
                        ProcesaCopiasCanvas(solicitud, solicitud.IdPlataforma);
                    }
                    else
                    {
                        archivoGenerado = await GeneraArchivoCSVAsync(solicitud, nombreArchivo, solicitud.IdPlataforma);
                    }
                    break;
                case 4:
                    archivoGenerado = await GenerarArchivoPlataforma4(solicitud, nombreArchivo);
                    break;
                default:
                    LogHelper.LogError(string.Empty, string.Empty, $"{Configuracions.PlataformaNoSoportado} {solicitud.IdPlataforma}", Configuracions.ProcesaSolicitud, null);
                    break;
            }

            return archivoGenerado;
        }

        private static async Task<bool> GenerarArchivoPlataforma4(Solicitud.Solicitud solicitud, string nombreArchivo)
        {
            bool archivoGenerado = false;

            if (solicitud.IdTipoSolicitud == 1)
            {
                archivoGenerado = await GeneraArchivoCSVAsync(solicitud, nombreArchivo, solicitud.IdPlataforma);
            }
            else if (solicitud.IdTipoSolicitud != 3 && solicitud.IdTipoSolicitud != 20)
            {
                archivoGenerado = GeneraArchivoXML(solicitud, nombreArchivo);
            }

            return archivoGenerado;
        }

        public static void EnviarNotificacion(int idSolicitud)
        {
            try
            {
                Solicitud.Solicitud solicitud = DataAccess.GetDatosSolicitud(idSolicitud);

                if (solicitud.Notificacion == 1)
                {
                    string htmlBody = ConstruirCuerpoCorreo(idSolicitud, solicitud);

                    if (!Utilities.SendMail(Configuracions.MailFrom, solicitud.Correo,
                        $"{Configuracions.CambioEstatus} {idSolicitud}-{solicitud.TipoSolicitud}", htmlBody))
                    {
                        LogHelper.LogError(string.Empty, string.Empty, $"{Configuracions.ErrorCorreoCambioEstatus} {idSolicitud}",
                            Configuracions.EnviarNotificacion, null);
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"{Configuracions.ErrorEnviarNotificacion} {idSolicitud}",
                    Configuracions.EnviarNotificacion, ex);
            }
        }

        private static string ConstruirCuerpoCorreo(int idSolicitud, Solicitud.Solicitud solicitud)
        {
            string[] instrucciones = solicitud.Instrucciones.Split('|');
            StringBuilder bodyBuilder = new StringBuilder();

            bodyBuilder.Append("<html><head><meta http-equiv=\"Content-Type\" content=\"text/html; charset=iso-8859-1\"/>")
                       .Append("<style type=\"text/css\">p{font-family: Arial, Helvetica, sans-serif; font-size: 10pt; color: #000000;}")
                       .Append("table{font-family: Arial, Helvetica, sans-serif; font-size: 10pt; color: #000000; cellpadding: 5;}")
                       .Append("li{font-family: Arial, Helvetica, sans-serif; font-size: 10pt; color: #000000;}</style></head><body>");
            bodyBuilder.Append($"<p>La solicitud {idSolicitud}-{solicitud.TipoSolicitud}, realizada en Mercurio, cambió de estatus:</p>");
            bodyBuilder.Append("<table border=\"1\" cellpadding=\"5\">");

            ConstruirEncabezadoTabla(bodyBuilder, solicitud);

            bodyBuilder.Append("<td><b>Estatus</b></td><td><b>Observaciones</b></td></tr>");
            ConstruirCuerpoTabla(bodyBuilder, instrucciones);

            bodyBuilder.Append("<p>Habilitación de Tecnologías de Información</br>Tecnológico de Monterrey</p></body></html>");
            return bodyBuilder.ToString();
        }

        private static void ConstruirEncabezadoTabla(StringBuilder bodyBuilder, Solicitud.Solicitud solicitud)
        {
            switch (solicitud.IdTipoSolicitud)
            {
                case 1:
                    ConstruirEncabezadoPlataforma(bodyBuilder, solicitud.IdPlataforma);
                    break;
                case 2:
                    bodyBuilder.Append("<tr><td><b>Curso origen</b></td><td><b>Curso destino</b></td>");
                    break;
                case 3:
                    bodyBuilder.Append("<tr><td><b>Clave</b></td><td><b>Usuario</b></td>");
                    break;
                case 4:
                    bodyBuilder.Append("<tr><td><b>Alta|Baja|Cambio</b></td><td><b>Username</b></td>");
                    break;
                case 19:
                    bodyBuilder.Append("<tr><td><b>Función</b></td><td><b>Curso</b></td>");
                    break;
                case 20:
                    bodyBuilder.Append("<tr><td><b>Tipo recurso</b></td><td><b>Clave</b></td><td><b>Usuario</b></td>");
                    break;
                case 21:
                    bodyBuilder.Append("<tr><td><b>Matrícula/Nómina</b></td>");
                    break;
                case 22:
                    bodyBuilder.Append("<tr><td><b>Clave curso</b></td><td><b>Clave sección</b></td>");
                    break;
                default:
                    throw new InvalidOperationException(Configuracions.TipoSolicitudInvalida);
            }
        }

        private static void ConstruirEncabezadoPlataforma(StringBuilder bodyBuilder, int idPlataforma)
        {
            switch (idPlataforma)
            {
                case 1:
                    bodyBuilder.Append("<tr><td><b>Clave curso</b></td><td><b>Nombre</b></td><td><b>Nodo</b></td>");
                    break;
                case 3:
                case 6:
                case 9:
                    bodyBuilder.Append("<tr><td><b>Clave curso</b></td><td><b>Nombre</b></td><td><b>Subcuenta</b></td>");
                    break;
                case 4:
                    bodyBuilder.Append("<tr><td><b>Clave curso</b></td><td><b>Nombre</b></td>");
                    break;
                default:
                    throw new InvalidOperationException(Configuracions.PlataformaInvalida);
            }
        }

        private static void ConstruirCuerpoTabla(StringBuilder bodyBuilder, string[] instrucciones)
        {
            int j = 1;

            foreach (string instruccion in instrucciones)
            {
                if (j == 1)
                    bodyBuilder.Append("<tr>");

                if (!string.IsNullOrEmpty(instruccion))
                    bodyBuilder.Append($"<td>{instruccion}</td>");

                if (j == 5)
                {
                    bodyBuilder.Append("</tr>");
                    j = 0;
                }
                j++;
            }
        }

        private static async Task<bool> GenerarArchivoPorTipoGeneralAsync(Solicitud.Solicitud solicitud, string nombreArchivo, string tipo)
        {
            switch (solicitud.IdPlataforma)
            {
                case 1:
                    return await GeneraArchivoTXT(solicitud, nombreArchivo, GetPathArchivosGeneradosVariable());

                case 3:
                case 6:
                case 9:
                    switch (tipo)
                    {
                        case "B":
                            return await GeneraArchivoTipoBCSV(solicitud, nombreArchivo);
                        case "C":
                            return await GeneraArchivoTipoCCSV(solicitud, nombreArchivo);
                        default:
                            return false;
                    }

                case 4:
                    switch (tipo)
                    {
                        case "B":
                            return GeneraArchivoTipoBXML(solicitud, nombreArchivo);
                        case "C":
                            return GeneraArchivoTipoCXML(solicitud, nombreArchivo);
                        default:
                            return await GenerarArchivoPorTipoDefaultAsync(solicitud, nombreArchivo);
                    }

                default:
                    LogHelper.LogError(string.Empty, string.Empty, $"Plataforma no soportada para tipo {tipo}: {solicitud.IdPlataforma}", Configuracions.ProcesaSolicitud, null);
                    return false;
            }
        }

        private static string GetPathArchivosGeneradosVariable()
        {
            return Configuracions.PathArchivosGenerados;
        }

        private async static Task<bool> GeneraArchivoTXT(Solicitud.Solicitud solicitud, string fileName, string PathArchivosGenerados)
        {
            try
            {
                string pathFile = PathArchivosGenerados + fileName;
                UTF8Encoding encoding = new UTF8Encoding(true);

                ArrayList instrucciones = DataAccess.GetInstruccionesPorSolicitud(solicitud.IdSolicitud, Configuracions.Validacion);

                // Generamos el archivo o abrimos el existente
                using (StreamWriter sw = new StreamWriter(pathFile, true, encoding))
                {
                    switch (solicitud.IdTipoSolicitud)
                    {
                        case 1: //Generar nuevo curso
                            await ProcesarSolicitudTipo1(instrucciones, sw, fileName);
                            break;
                        case 2: //Copiar contenido a curso
                            await ProcesarSolicitudTipo2(instrucciones, sw, fileName);
                            break;
                        case 3: //Enrolar usuario
                            await ProcesarSolicitudTipo3(solicitud, instrucciones, sw, fileName);
                            break;
                        case 4: //ABC de cuentas genéricas
                            await ProcesarSolicitudTipo4(instrucciones, sw, fileName);
                            break;
                        case 19: //Activar-Desactivar cursos
                            await ProcesarSolicitudTipo19(solicitud, instrucciones, sw, fileName);
                            break;
                        case 20: //Desenrolar usuario
                            await ProcesarSolicitudTipo20(solicitud, instrucciones, sw, fileName);
                            break;
                        case 21: //Cuentas institucionales
                            await ProcesarSolicitudTipo21(instrucciones, sw, fileName);
                            break;
                        default:
                            throw new InvalidOperationException(Configuracions.InvalidAction);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al generar el archivo TXT {fileName}", Configuracions.GeneraArchivoTXT, ex);
                return false;
            }
        }

        private async static Task ProcesarSolicitudTipo1(ArrayList instrucciones, StreamWriter sw, string fileName)
        {
            await sw.WriteLineAsync("external_course_key|course_id|course_name|data_source_key|available_ind|row_status|external_association_key|primary_external_node_key");
            foreach (Instruccion.Instruccion instruccion in instrucciones)
            {
                await sw.WriteLineAsync($"{instruccion.Parametro07}|{instruccion.Parametro07}|{instruccion.Parametro06}|{DateTime.Now.Year.ToString().Substring(2, 2)}99|Y|Enabled|{instruccion.Parametro07}.{instruccion.Parametro08}|{instruccion.Parametro08}");
                ActualizarInstruccion(instruccion, fileName);
            }
        }

        private async static Task ProcesarSolicitudTipo2(ArrayList instrucciones, StreamWriter sw, string fileName)
        {
            await sw.WriteLineAsync("external_course_key|course_id|template_course_key|data_source_key");
            foreach (Instruccion.Instruccion instruccion in instrucciones)
            {
                await sw.WriteLineAsync($"{instruccion.Parametro02}|{instruccion.Parametro02}|{instruccion.Parametro01}|{DateTime.Now.Year.ToString().Substring(2, 2)}99");
                ActualizarInstruccion(instruccion, fileName);
            }
        }

        private async static Task ProcesarSolicitudTipo3(Solicitud.Solicitud solicitud, ArrayList instrucciones, StreamWriter sw, string fileName)
        {
            await sw.WriteLineAsync($"{(solicitud.IdTipoRecurso == 2 ? "external_organization_key" : "external_course_key")}|data_source_key|external_person_key|role|available_ind|row_status");
            foreach (Instruccion.Instruccion instruccion in instrucciones)
            {
                await sw.WriteLineAsync($"{instruccion.Parametro01}|{DateTime.Now.Year.ToString().Substring(2, 2)}99|{instruccion.Parametro03.ToLower()}|{instruccion.Parametro02}|Y|Enabled");
                ActualizarInstruccion(instruccion, fileName);
            }
        }

        private async static Task ProcesarSolicitudTipo4(ArrayList instrucciones, StreamWriter sw, string fileName)
        {
            await sw.WriteLineAsync("external_person_key|data_source_key|firstname|lastname|user_id|passwd|email|available_ind|row_status");
            foreach (Instruccion.Instruccion instruccion in instrucciones)
            {
                await sw.WriteLineAsync($"{instruccion.Parametro03.ToLower()}|{DateTime.Now.Year.ToString().Substring(2, 2)}99|{instruccion.Parametro05}|{instruccion.Parametro06}|{instruccion.Parametro03}|{instruccion.Parametro08}|{instruccion.Parametro07}|Y|Enabled");
                ActualizarInstruccion(instruccion, fileName);
            }
        }

        private async static Task ProcesarSolicitudTipo19(Solicitud.Solicitud solicitud, ArrayList instrucciones, StreamWriter sw, string fileName)
        {
            await sw.WriteLineAsync("external_course_key|course_id|available_ind");
            foreach (Instruccion.Instruccion instruccion in instrucciones)
            {
                await sw.WriteLineAsync($"{instruccion.Parametro01}|{instruccion.Parametro01}|{(solicitud.Funcion == "D" ? "N" : "Y")}");
                ActualizarInstruccion(instruccion, fileName);
            }
        }

        private async static Task ProcesarSolicitudTipo20(Solicitud.Solicitud solicitud, ArrayList instrucciones, StreamWriter sw, string fileName)
        {
            await sw.WriteLineAsync($"{(solicitud.IdTipoRecurso == 2 ? "external_organization_key" : "external_course_key")}|external_person_key|available_ind|row_status");
            foreach (Instruccion.Instruccion instruccion in instrucciones)
            {
                await sw.WriteLineAsync($"{instruccion.Parametro01}|{instruccion.Parametro02}|N|Enabled");
                ActualizarInstruccion(instruccion, fileName);
            }
        }

        private async static Task ProcesarSolicitudTipo21(ArrayList instrucciones, StreamWriter sw, string fileName)
        {
            await sw.WriteLineAsync("external_person_key|data_source_key|firstname|lastname|user_id|email|available_ind|row_status");

            foreach (Instruccion.Instruccion instruccion in instrucciones)
            {
                var persona = ObtenerPersona(instruccion.Parametro01.ToUpper());
                var correo = ObtenerCorreoElectronico(persona, instruccion.Parametro01.ToUpper());

                string nombre = persona?.data?.attributes?.nombre ?? "";
                string paterno = persona?.data?.attributes?.apellidoPaterno ?? "";
                string materno = persona?.data?.attributes?.apellidoMaterno ?? "";

                await sw.WriteLineAsync($"{instruccion.Parametro01.ToLower()}|{DateTime.Now.Year.ToString().Substring(2, 2)}99|{nombre}|{paterno} {materno}|{instruccion.Parametro01.ToLower()}|{correo}|Y|Enabled");

                ActualizarInstruccion(instruccion, fileName);
            }
        }

        private static Persona.Persona ObtenerPersona(string clavePersona)
        {
            // Obtener la persona desde el sistema
            return Mdm.GetPersona(clavePersona);
        }

        private static string ObtenerCorreoElectronico(Persona.Persona persona, string clavePersona)
        {
            if (persona?.included != null)
            {
                string tipoCorreo = ObtenerTipoCorreo(clavePersona);
                foreach (var item in persona.included)
                {
                    if (item.type == "correos - electronicos" &&
                        item.attributes.claveTipoCorreoElectronico == tipoCorreo &&
                        item.attributes.indicadorEstatusActivo)
                    {
                        return item.attributes.correoElectronico;
                    }
                }
            }
            return "";
        }

        private static string ObtenerTipoCorreo(string clavePersona)
        {
            string inicial = clavePersona.Substring(0, 1);

            if (inicial == "A")
                return "A"; // Tipo A
            else if (inicial == "L")
                return "E"; // Tipo E
            else
                return "P"; // Otro tipo (por defecto P)
        }

        private static string InicializaInstruccion(Instruccion.Instruccion instruccion, string fileName)
        {
            instruccion.ClaveEstatus = Configuracions.Archivo;
            instruccion.Observaciones = Configuracions.InstruccionValida;
            instruccion.Archivo = fileName;
            instruccion.ClaveTipoError = "";
            return DataAccess.UpdateInstruccion(instruccion);
        }

        public static async Task GenerarArchivoAsync(Solicitud.Solicitud solicitud, ArrayList instrucciones, StreamWriter sw, string fileName, int caso)
        {
            bool enTec = false;
            Canvas canvasTec = new Canvas("", "");

            // Escribir encabezado según el tipo de recurso y plataforma
            if (solicitud.IdTipoRecurso == 1)
            {
                if (solicitud.IdPlataforma == 9)
                    await sw.WriteLineAsync($"course_id,user_id,role,status,root_account");
                else
                    await sw.WriteLineAsync($"course_id,user_id,role,status");
            }
            else if (solicitud.IdTipoRecurso == 3)
            {
                if (caso == 3)
                {
                    if (solicitud.IdPlataforma == 9)
                        await sw.WriteLineAsync($"section_id,user_id,role,status,root_account");
                    else
                        await sw.WriteLineAsync($"section_id,user_id,role,status");
                }
                else
                {
                    if (solicitud.IdPlataforma == 9)
                        await sw.WriteLineAsync($"section_id,user_id,role,status,limit_section_privileges,root_account");
                    else
                        await sw.WriteLineAsync($"section_id,user_id,role,status,limit_section_privileges");
                }

            }

            // Procesar cada instrucción
            foreach (Instruccion.Instruccion instruccion in instrucciones)
            {
                if (solicitud.IdPlataforma == 9)
                {
                    bool existeUsername = await canvasTec.CheckUsernameExisteAsync(instruccion.Parametro02);
                    if (caso == 3)
                        existeUsername = await canvasTec.CheckUsernameExisteAsync(instruccion.Parametro03);

                    if (!existeUsername)
                    {
                        canvasTec = new Canvas(Configuracions.HostNameCanvas, Configuracions.TokenString);
                        if (caso == 3)
                            existeUsername = await canvasTec.CheckUsernameExisteAsync(instruccion.Parametro03);
                        else
                            existeUsername = await canvasTec.CheckUsernameExisteAsync(instruccion.Parametro02);

                        if (existeUsername)
                            enTec = true;
                    }
                }

                string userId = string.Empty;
                string sectionPrivileges = string.Empty;
                string status = string.Empty;
                string rootAccount;

                if (caso == 3)
                {
                    if (solicitud.IdPlataforma == 9 && enTec)
                        userId = await canvasTec.GetUserIDAsync(instruccion.Parametro03, "");
                }
                else
                {
                    if (solicitud.IdPlataforma == 9 && enTec)
                        userId = await canvasTec.GetUserIDAsync(instruccion.Parametro02, "");
                }
                if (caso == 3)
                    sectionPrivileges = solicitud.IdTipoRecurso == 3 ? (solicitud.IdPlataforma == 6 ? ",TRUE" : ",FALSE") : "";
                else
                    status = (solicitud.IdPlataforma == 6) ? instruccion.Parametro04 : "deleted";

                rootAccount = (solicitud.IdPlataforma == 9)
                    ? "," + (enTec ? ConfigurationManager.AppSettings["RootAccount"] : ConfigurationManager.AppSettings["RootAccountConoceTec"])
                    : "";

                if (caso == 3)
                    await sw.WriteLineAsync($"{instruccion.Parametro01},{userId},{instruccion.Parametro02},active{sectionPrivileges}{rootAccount}");
                else
                    await sw.WriteLineAsync($"{instruccion.Parametro01},{userId},{instruccion.Parametro03},{status}{rootAccount}");

                string resultado = InicializaInstruccion(instruccion, fileName);
                if (resultado != Configuracions.OpExitosa)
                {
                    LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                }
            }
        }

        private static async Task<bool> GeneraArchivoCSVAsync(Solicitud.Solicitud solicitud, string fileName, int idPlataforma)
        {
            try
            {
                string pathFile = Configuracions.PathArchivosGenerados + fileName;
                UTF8Encoding encoding = new UTF8Encoding();
                Canvas canvas = new Canvas("", "");

                switch (idPlataforma)
                {
                    case 3:
                        canvas = new Canvas(Configuracions.HostNameCanvas, Configuracions.TokenString);
                        break;
                    case 6:
                        canvas = new Canvas(ConfigurationManager.AppSettings["HostNameCanvasPrepanet"], ConfigurationManager.AppSettings["TokenPrepanet"]);
                        break;
                    case 9:
                        if (solicitud.IdTipoSolicitud == 21)
                            canvas = new Canvas(Configuracions.HostNameCanvas, Configuracions.TokenString);
                        else
                            canvas = new Canvas(ConfigurationManager.AppSettings["HostNameCanvasConoceTec"], ConfigurationManager.AppSettings["TokenConoceTec"]);
                        break;
                }

                ArrayList instrucciones = DataAccess.GetInstruccionesPorSolicitud(solicitud.IdSolicitud, Configuracions.Validacion);

                //Genereamos el archivo o abrimos el existente
                using (StreamWriter sw = new StreamWriter(pathFile, true, encoding))
                {
                    switch (solicitud.IdTipoSolicitud)
                    {
                        case 1: //Generar nuevo curso
                            switch (solicitud.IdPlataforma)
                            {
                                case 3:
                                case 9:
                                    await sw.WriteLineAsync("course_id,short_name,long_name,account_id,status,term_id,integration_id");
                                    foreach (Instruccion.Instruccion instruccion in instrucciones)
                                    {
                                        await sw.WriteLineAsync($"{instruccion.Parametro07},{instruccion.Parametro07},\"{instruccion.Parametro06}\",{instruccion.Parametro09},active,{(solicitud.IdPlataforma == 3 ? "202099" : "009999")},MERCURIO_{instruccion.Parametro07}");

                                        string resultado = InicializaInstruccion(instruccion, fileName);
                                        if (resultado != Configuracions.OpExitosa)
                                        {
                                            LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                        }
                                    }
                                    break;
                                case 4:
                                    await sw.WriteLineAsync("sourcedId,status,dateLastModified,courseSourcedId,termSourcedIds,title");
                                    foreach (Instruccion.Instruccion instruccion in instrucciones)
                                    {
                                        await sw.WriteLineAsync($"{instruccion.Parametro07},active,{DateTime.Now.Year.ToString()}-{DateTime.Now.Month.ToString().PadLeft(2, '0')}-{DateTime.Now.Day.ToString().PadLeft(2, '0')},NOBANNER1000,202099,\"{instruccion.Parametro06}\"");

                                        string resultado = InicializaInstruccion(instruccion, fileName);
                                        if (resultado != Configuracions.OpExitosa)
                                        {
                                            LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                        }
                                    }
                                    break;
                                case 6:
                                    await sw.WriteLineAsync("course_id,short_name,long_name,account_id,term_id,status,course_format,blueprint_course_id,integration_id");
                                    foreach (Instruccion.Instruccion instruccion in instrucciones)
                                    {
                                        await sw.WriteLineAsync($"{instruccion.Parametro07},\"{instruccion.Parametro06}\",\"{instruccion.Parametro06}\",{instruccion.Parametro09},{instruccion.Parametro13},active,online,{instruccion.Parametro14},MERCURIO_{instruccion.Parametro07}");

                                        string resultado = InicializaInstruccion(instruccion, fileName);
                                        if (resultado != Configuracions.OpExitosa)
                                        {
                                            LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                        }
                                    }
                                    break;
                                default:
                                    throw new InvalidOperationException(Configuracions.InvalidAction);
                            }
                            break;
                        case 3: //Enrolar usuario

                            await GenerarArchivoAsync(solicitud, instrucciones, sw, fileName, solicitud.IdTipoSolicitud);

                            break;
                        case 4: //ABC de cuentas genéricas
                            await sw.WriteLineAsync("login_id,user_id,first_name,last_name,password,email,status,integration_id");
                            foreach (Instruccion.Instruccion instruccion in instrucciones)
                            {
                                await sw.WriteLineAsync($"{instruccion.Parametro03},{instruccion.Parametro03},\"{instruccion.Parametro05}\",\"{instruccion.Parametro06}\",\"{instruccion.Parametro08}\",{instruccion.Parametro07},active,MERCURIO_{instruccion.Parametro03}");

                                string resultado = InicializaInstruccion(instruccion, fileName);
                                if (resultado != Configuracions.OpExitosa)
                                {
                                    LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                }
                            }
                            break;
                        case 19: //Activar-Desactivar cursos
                            await sw.WriteLineAsync("course_id,short_name,long_name,status,integration_id");
                            foreach (Instruccion.Instruccion instruccion in instrucciones)
                            {
                                CourseCanvas.CourseCanvas course = canvas.GetCurso(instruccion.Parametro01);
                                if (course.id != null)
                                {
                                    await sw.WriteLineAsync($"{instruccion.Parametro01},{instruccion.Parametro01},\"{course.name}\",{(solicitud.Funcion == "D" ? "completed" : "active")},MERCURIO_{instruccion.Parametro01}");

                                    string resultado = InicializaInstruccion(instruccion, fileName);
                                    if (resultado != Configuracions.OpExitosa)
                                    {
                                        LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                    }
                                }
                                else
                                {
                                    instruccion.ClaveEstatus = Configuracions.Error;
                                    instruccion.Observaciones = $"No fue posible encontrar el nombre del curso {instruccion.Parametro01} en Canvas";
                                    instruccion.ClaveTipoError = "CursoNoExiste";
                                    string resultado = DataAccess.UpdateInstruccion(instruccion);
                                    if (resultado != Configuracions.OpExitosa)
                                    {
                                        LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                    }
                                }
                            }
                            break;
                        case 20: //Desenrolar usuario

                            await GenerarArchivoAsync(solicitud, instrucciones, sw, fileName, solicitud.IdTipoSolicitud);

                            break;
                        case 21: //Cuentas institucionales
                            bool header = false;
                            foreach (Instruccion.Instruccion instruccion in instrucciones)
                            {
                                string nombre = ""; string paterno = ""; string materno = ""; Decimal pidm = 0; string correo = ""; string arroba = "";
                                if (instruccion.Parametro01.ToUpper().StartsWith("T")) //Alumnos Tecmilenio
                                {
                                    Identificadores.Identificadores identificadores = Banner.GetIdentificadoresTecmilenio(instruccion.Parametro01.ToUpper());
                                    if ((identificadores != null) && (identificadores.data != null))
                                    {
                                        for (int i = 0; i < identificadores.data.Length; i++)
                                        {
                                            nombre = identificadores.data[i].attributes.nombre;
                                            paterno = identificadores.data[i].attributes.apellidoPaterno;
                                            materno = identificadores.data[i].attributes.apellidoMaterno;
                                            arroba = identificadores.data[i].attributes.arroba;
                                        }
                                        correo = $"{instruccion.Parametro01.ToUpper().Replace("T", "al")}@tecmilenio.mx";

                                        pidm = Convert.ToInt32(arroba.Replace("@", ""));

                                        bool sinPIDM = false;
                                        UserCanvas.UserCanvas user = await canvas.GetUsuarioAsync("", pidm.ToString()); //Búsqueda por arroba
                                        if (user == null)
                                        {
                                            sinPIDM = true;
                                            user = await canvas.GetUsuarioAsync("", instruccion.Parametro01.ToUpper().Replace("T0", "UTM")); //Búsqueda por UTM + matrícula
                                        }

                                        if ((user != null) && (user.id != null) && (user.login_id != instruccion.Parametro01.ToUpper().Replace("T", "AL")))
                                        {
                                            Login.Login loginSave = canvas.SaveLogin(user.id, instruccion.Parametro01.ToUpper().Replace("T", "AL"), (sinPIDM ? pidm.ToString() : ""), $"MERCURIO_{pidm}");
                                            if (loginSave.id != null)
                                            {
                                                instruccion.ClaveEstatus = Configuracions.Terminada;
                                                instruccion.Observaciones = Configuracions.Instruccion;
                                                instruccion.ClaveTipoError = "";
                                                string resultado = DataAccess.UpdateInstruccion(instruccion);
                                                if (resultado != Configuracions.OpExitosa)
                                                {
                                                    LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                                }
                                            }
                                            else
                                            {
                                                instruccion.ClaveEstatus = Configuracions.Error;
                                                instruccion.Observaciones = $"No fue posible agregar el login {instruccion.Parametro01} al user {user.id}";
                                                instruccion.ClaveTipoError = Configuracions.UsernameInvalido;
                                                string resultado = DataAccess.UpdateInstruccion(instruccion);
                                                if (resultado != Configuracions.OpExitosa)
                                                {
                                                    LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (!header)
                                            {
                                                await sw.WriteLineAsync("login_id,first_name,last_name,user_id,email,status,integration_id,password");
                                                header = true;
                                            }
                                            await sw.WriteLineAsync($"{instruccion.Parametro01.ToUpper().Replace("T", "AL")},\"{nombre}\",\"{paterno} {materno}\",{pidm},{correo},active,MERCURIO_{pidm},{instruccion.Parametro02}");

                                            string resultado = InicializaInstruccion(instruccion, fileName);
                                            if (resultado != Configuracions.OpExitosa)
                                            {
                                                LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        instruccion.ClaveEstatus = Configuracions.Error;
                                        instruccion.Observaciones = $"La cuenta institucional {instruccion.Parametro01} no es válida";
                                        instruccion.ClaveTipoError = Configuracions.UsernameInvalido;
                                        string resultado = DataAccess.UpdateInstruccion(instruccion);
                                        if (resultado != Configuracions.OpExitosa)
                                        {
                                            LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                        }
                                    }
                                }
                                else
                                {
                                    Persona.Persona persona = Mdm.GetPersona(instruccion.Parametro01.ToUpper());
                                    if ((persona != null) && (persona.data != null))
                                    {
                                        nombre = persona.data.attributes.nombre;
                                        paterno = persona.data.attributes.apellidoPaterno;
                                        materno = persona.data.attributes.apellidoMaterno;
                                        pidm = persona.data.attributes.claveIdentidad;
                                        if (persona.included != null)
                                        {
                                            string inicial = instruccion.Parametro01.ToUpper().Substring(0, 1);
                                            string tipo = ObtenerTipoCorreo(inicial);

                                            for (int i = 0; i < persona.included.Length; i++)
                                            {
                                                if ((persona.included[i].type == "correos-electronicos") && (persona.included[i].attributes.claveTipoCorreoElectronico == tipo) && persona.included[i].attributes.indicadorEstatusActivo)
                                                    correo = persona.included[i].attributes.correoElectronico;
                                            }
                                        }
                                        if (pidm > 0)
                                        {
                                            UserCanvas.UserCanvas user = await canvas.GetUsuarioAsync("", pidm.ToString());
                                            if ((user != null) && (user.id != null) && (user.login_id != instruccion.Parametro01.ToUpper()))
                                            {
                                                Login.Login loginSave = canvas.SaveLogin(user.id, instruccion.Parametro01.ToUpper(), "", $"MERCURIO_{pidm}");
                                                if (loginSave.id != null)
                                                {
                                                    instruccion.ClaveEstatus = Configuracions.Terminada;
                                                    instruccion.Observaciones = Configuracions.Instruccion;
                                                    instruccion.ClaveTipoError = "";
                                                    string resultado = DataAccess.UpdateInstruccion(instruccion);
                                                    if (resultado != Configuracions.OpExitosa)
                                                        LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                                }
                                                else
                                                {
                                                    instruccion.ClaveEstatus = Configuracions.Error;
                                                    instruccion.Observaciones = $"No fue posible agregar el login {instruccion.Parametro01} al user {user.id}";
                                                    instruccion.ClaveTipoError = Configuracions.UsernameInvalido;
                                                    string resultado = DataAccess.UpdateInstruccion(instruccion);
                                                    if (resultado != Configuracions.OpExitosa)
                                                        LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                                }
                                            }
                                            else
                                            {
                                                if (!header)
                                                {
                                                    await sw.WriteLineAsync("login_id,first_name,last_name,user_id,email,status,integration_id,password");
                                                    header = true;
                                                }
                                                await sw.WriteLineAsync($"{instruccion.Parametro01.ToUpper()},\"{nombre}\",\"{paterno} {materno}\",{pidm},{correo},active,MERCURIO_{pidm},{instruccion.Parametro02}");

                                                string resultado = InicializaInstruccion(instruccion, fileName);
                                                if (resultado != Configuracions.OpExitosa)
                                                {
                                                    LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            instruccion.ClaveEstatus = Configuracions.Error;
                                            instruccion.Observaciones = $"No fue posible obtener el PIDM de la cuenta institucional {instruccion.Parametro01}";
                                            instruccion.ClaveTipoError = Configuracions.UsernameInvalido;
                                            string resultado = DataAccess.UpdateInstruccion(instruccion);
                                            if (resultado != Configuracions.OpExitosa)
                                            {
                                                LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        instruccion.ClaveEstatus = Configuracions.Error;
                                        instruccion.Observaciones = $"La cuenta institucional {instruccion.Parametro01} no es válida";
                                        instruccion.ClaveTipoError = Configuracions.UsernameInvalido;
                                        string resultado = DataAccess.UpdateInstruccion(instruccion);
                                        if (resultado != Configuracions.OpExitosa)
                                        {
                                            LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                        }
                                    }
                                }
                            }
                            break;
                        case 22: //Generar secciones
                            await sw.WriteLineAsync($"section_id,course_id,name,status,integration_id");
                            foreach (Instruccion.Instruccion instruccion in instrucciones)
                            {
                                await sw.WriteLineAsync($"{instruccion.Parametro02},{instruccion.Parametro01},\"{instruccion.Parametro02}\",active,MERCURIO_{instruccion.Parametro02}");

                                string resultado = InicializaInstruccion(instruccion, fileName);
                                if (resultado != Configuracions.OpExitosa)
                                {
                                    LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoCSV, null);
                                }
                            }
                            break;
                        default:
                            throw new InvalidOperationException(Configuracions.InvalidAction);
                    }
                }
                FileInfo fileInfo = new FileInfo(pathFile);
                if ((fileInfo.Exists) && (fileInfo.Length == 0)) //Eliminar el archivo si no tiene contenido
                    fileInfo.Delete();
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al generar el archivo CSV {fileName}", Configuracions.GeneraArchivoCSV, ex);
                return false;
            }
        }

        private static void ProcesaCopiasCanvas(Solicitud.Solicitud solicitud, int idPlataforma)
        {
            try
            {
                Canvas canvas = ObtenerCanvasPorPlataforma(idPlataforma);

                ArrayList instrucciones = DataAccess.GetInstruccionesPorSolicitud(solicitud.IdSolicitud, Configuracions.Validacion);
                foreach (Instruccion.Instruccion instruccion in instrucciones)
                {
                    if (solicitud.IdTipoCopia == 0)
                    {
                        ProcesarCopiaContenido(instruccion, canvas);
                    }
                    else
                    {
                        ProcesarAsociacionBlueprint(instruccion, canvas);
                    }
                }

                ProcesarBlueprints(solicitud, canvas);
                ActualizarEstatusSolicitud(solicitud);
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al procesar las copias de la solicitud {solicitud.IdSolicitud}", Configuracions.ProcesaCopiasCanvas, ex);
            }
        }

        private static Canvas ObtenerCanvasPorPlataforma(int idPlataforma)
        {
            switch (idPlataforma)
            {
                case 3:
                    return new Canvas(Configuracions.HostNameCanvas, Configuracions.TokenString);
                case 6:
                    return new Canvas(ConfigurationManager.AppSettings["HostNameCanvasPrepanet"], ConfigurationManager.AppSettings["TokenPrepanet"]);
                case 9:
                    return new Canvas(ConfigurationManager.AppSettings["HostNameCanvasConoceTec"], ConfigurationManager.AppSettings["TokenConoceTec"]);
                default:
                    throw new InvalidOperationException(Configuracions.InvalidAction);
            }
        }

        private static void ProcesarCopiaContenido(Instruccion.Instruccion instruccion, Canvas canvas)
        {
            ContentMigration.ContentMigration contentMigration = canvas.EnviarCopia(instruccion.Parametro01, instruccion.Parametro02);

            if (contentMigration.id > 0)
            {
                ActualizarInstruccion(instruccion, Configuracions.Terminada, Configuracions.Instruccion);
            }
            else
            {
                ActualizarInstruccion(instruccion, Configuracions.Error, $"La copia de contenido del curso {instruccion.Parametro01} a {instruccion.Parametro02} no pudo ser procesada", Configuracions.CopiaNoProcesada);
            }
        }

        private static void ProcesarAsociacionBlueprint(Instruccion.Instruccion instruccion, Canvas canvas)
        {
            bool asociar = true;
            CourseCanvas.CourseCanvas course = canvas.GetCurso(instruccion.Parametro02);

            if (course.id != null)
            {
                string plantilla = canvas.GetPlantilla(instruccion.Parametro02);
                if (plantilla != "")
                {
                    Resultado.Resultado resultadoCanvas = canvas.DesasociarBlueprint(course.id, plantilla);
                    if (resultadoCanvas.success)
                    {
                        ProcesarCursoReset(course, canvas, instruccion);
                    }
                    else
                    {
                        asociar = false;
                        ActualizarInstruccion(instruccion, Configuracions.Error, $"No fue posible desasociar el blueprint {plantilla} del curso {instruccion.Parametro02}", Configuracions.CopiaNoProcesada);
                    }
                }

                if (asociar)
                {
                    Resultado.Resultado resultadoCanvas = canvas.AsociarBlueprint(course.id, instruccion.Parametro01);
                    if (!resultadoCanvas.success)
                    {
                        ActualizarInstruccion(instruccion, Configuracions.Error, $"No fue posible asociar el blueprint {instruccion.Parametro01} al curso {instruccion.Parametro02}", Configuracions.CopiaNoProcesada);
                    }
                }
            }
            else
            {
                ActualizarInstruccion(instruccion, Configuracions.Error, $"No fue posible encontrar el ID del curso {instruccion.Parametro02} en Canvas", "CursoNoExiste");
            }
        }

        private static void ProcesarCursoReset(CourseCanvas.CourseCanvas course, Canvas canvas, Instruccion.Instruccion instruccion)
        {
            CourseCanvas.CourseCanvas courseReset = canvas.ResetearCurso(course.id);
            if (courseReset.id != null)
            {
                course.id = courseReset.id;
            }
            else
            {
                ActualizarInstruccion(instruccion, Configuracions.Error, $"No fue posible resetear el curso {instruccion.Parametro02} después de desasociarle el blueprint", Configuracions.CopiaNoProcesada);
            }
        }

        private static void ProcesarBlueprints(Solicitud.Solicitud solicitud, Canvas canvas)
        {
            ArrayList blueprints = DataAccess.GetBlueprintsPorSolicitud(solicitud.IdSolicitud, Configuracions.Validacion);

            foreach (string blueprint in blueprints)
            {
                BlueprintMigration.BlueprintMigration blueprintMigration = canvas.EjecutarBlueprint(blueprint);

                if (blueprintMigration.id != null)
                {
                    DataAccess.UpdateInstruccionPorBlueprint(Configuracions.Terminada, "La solicitud se procesó exitosamente (las copias se enviaron a la plataforma)", solicitud.IdSolicitud, "", Configuracions.Validacion, blueprint);
                }
                else
                {
                    DataAccess.UpdateInstruccionPorSolicitud(Configuracions.Error, $"No fue posible ejecutar la migración del blueprint {blueprint}", solicitud.IdSolicitud, Configuracions.CopiaNoProcesada, Configuracions.Validacion);
                }
            }
        }

        private static void ActualizarEstatusSolicitud(Solicitud.Solicitud solicitud)
        {
            string resultado = DataAccess.UpdateSolicitud(solicitud.IdSolicitud, Configuracions.Terminada, "La solicitud se procesó exitosamente (las copias se enviaron a la plataforma)", "");

            if (resultado == Configuracions.OpExitosa)
            {
                EnviarNotificacion(solicitud.IdSolicitud);
            }
            else
            {
                LogHelper.LogError(string.Empty, string.Empty, $"{Configuracions.ErrorActualizarEstatus} {solicitud.IdSolicitud} - {resultado}", Configuracions.ProcesaCopiasCanvas, null);
            }
        }

        private async static Task<bool> GeneraArchivoTipoBCSV(Solicitud.Solicitud solicitud, string fileName)
        {
            try
            {
                string resultado = "";
                string pathFile = Configuracions.PathArchivosGenerados + fileName;
                UTF8Encoding encoding = new UTF8Encoding();

                ArrayList instrucciones = DataAccess.GetInstruccionesPorSolicitud(solicitud.IdSolicitud, Configuracions.Validacion);

                //Genereamos el archivo o abrimos el existente
                using (StreamWriter sw = new StreamWriter(pathFile, true, encoding))
                {
                    await sw.WriteLineAsync("user_id,login_id,status,integration_id");
                    foreach (Instruccion.Instruccion instruccion in instrucciones)
                    {
                        await sw.WriteLineAsync($"{instruccion.Parametro11},{instruccion.Parametro11},deleted,MERCURIO_{instruccion.Parametro11}");

                        instruccion.ClaveEstatus = Configuracions.Archivo;
                        instruccion.Observaciones = Configuracions.InstruccionValida;
                        instruccion.Archivo = fileName;
                        instruccion.ClaveTipoError = "";
                        resultado = DataAccess.UpdateInstruccion(instruccion);
                        if (resultado != Configuracions.OpExitosa)
                        {
                            LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", "GeneraArchivoTipoBCSV", null);
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al generar el archivo CSV tipo B {fileName}", "GeneraArchivoTipoBCSV", ex);
                return false;
            }
        }

        private static void ActualizarInstruccion(Instruccion.Instruccion instruccion, string fileName)
        {
            instruccion.ClaveEstatus = Configuracions.Archivo;
            instruccion.Observaciones = Configuracions.InstruccionValida;
            instruccion.Archivo = fileName;
            instruccion.ClaveTipoError = "";
            string resultado = DataAccess.UpdateInstruccion(instruccion);
            if (resultado != Configuracions.OpExitosa)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoTXT, null);
            }
        }

        private static void ActualizarInstruccion(Instruccion.Instruccion instruccion, string estatus, string observaciones, string tipoError = null)
        {
            instruccion.ClaveEstatus = estatus;
            instruccion.Observaciones = observaciones;
            if (!string.IsNullOrEmpty(tipoError))
            {
                instruccion.ClaveTipoError = tipoError;
            }

            string resultado = DataAccess.UpdateInstruccion(instruccion);
            if (resultado != Configuracions.OpExitosa)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.ProcesaCopiasCanvas, null);
            }
        }

        private async static Task<bool> GeneraArchivoTipoCCSV(Solicitud.Solicitud solicitud, string fileName)
        {
            try
            {
                string pathFile = Configuracions.PathArchivosGenerados + fileName;
                UTF8Encoding encoding = new UTF8Encoding();

                ArrayList instrucciones = DataAccess.GetInstruccionesPorSolicitud(solicitud.IdSolicitud, Configuracions.Validacion);

                // Generamos el archivo o abrimos el existente
                using (StreamWriter sw = new StreamWriter(pathFile, true, encoding))
                {
                    bool poneHeader = true;
                    foreach (Instruccion.Instruccion instruccion in instrucciones)
                    {
                        // Escribimos el encabezado solo una vez
                        if (poneHeader)
                        {
                            await EscribirEncabezado(sw, instruccion);
                            poneHeader = false;
                        }

                        // Escribimos la línea de datos
                        string linea = GenerarLinea(instruccion);
                        await sw.WriteLineAsync(linea);

                        // Actualizamos la instrucción
                        ActualizarInstruccion(instruccion, fileName);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al generar el archivo CSV tipo C {fileName}", "GeneraArchivoTipoCCSV", ex);
                return false;
            }
        }

        private async static Task EscribirEncabezado(StreamWriter sw, Instruccion.Instruccion instruccion)
        {
            StringBuilder headerBuilder = new StringBuilder("login_id,user_id,status,integration_id");

            if (!string.IsNullOrEmpty(instruccion.Parametro05))
                headerBuilder.Append(",first_name");
            if (!string.IsNullOrEmpty(instruccion.Parametro06))
                headerBuilder.Append(",last_name");
            if (!string.IsNullOrEmpty(instruccion.Parametro08))
                headerBuilder.Append(",password");
            if (!string.IsNullOrEmpty(instruccion.Parametro07))
                headerBuilder.Append(",email");

            await sw.WriteLineAsync(headerBuilder.ToString());
        }

        private static string GenerarLinea(Instruccion.Instruccion instruccion)
        {
            StringBuilder lineaBuilder = new StringBuilder($"{instruccion.Parametro11},{instruccion.Parametro11},active,MERCURIO_{instruccion.Parametro11}");

            if (!string.IsNullOrEmpty(instruccion.Parametro05))
                lineaBuilder.Append($",\"{instruccion.Parametro05}\"");
            if (!string.IsNullOrEmpty(instruccion.Parametro06))
                lineaBuilder.Append($",\"{instruccion.Parametro06}\"");
            if (!string.IsNullOrEmpty(instruccion.Parametro08))
                lineaBuilder.Append($",\"{instruccion.Parametro08}\"");
            if (!string.IsNullOrEmpty(instruccion.Parametro07))
                lineaBuilder.Append($",\"{instruccion.Parametro07}\"");

            return lineaBuilder.ToString();
        }

        private static bool GeneraArchivoXML(Solicitud.Solicitud solicitud, string fileName)
        {
            string resultado = "";
            StringBuilder bodyBuilder = new StringBuilder();
            string pathFile = Configuracions.PathArchivosGenerados + fileName;
            XmlWriterSettings settings = new XmlWriterSettings
            {
                Indent = true,
                NewLineOnAttributes = true,
                Encoding = Encoding.GetEncoding("UTF-8")
            };
            XmlWriter writer = null;
            try
            {
                ArrayList instrucciones = DataAccess.GetInstruccionesPorSolicitud(solicitud.IdSolicitud, Configuracions.Validacion);
                if ((instrucciones != null) && (instrucciones.Count > 0))
                {
                    decimal pidm;
                    switch (solicitud.IdTipoSolicitud)
                    {
                        case 3: //Enrolar usuario
                            Elumen elumen = new Elumen();
                            string[] resultadoEnrolamiento;
                            bool enviarCorreo = false;
                            bodyBuilder.Append(Configuracions.HtmlBody);
                            bodyBuilder.Append("<p>Se solicita realizar los siguientes enrolamientos en Elumen:</p><table border=\"1\" cellpadding=\"5\">");
                            bodyBuilder.Append("<tr><td><b>courseId</b></td><td><b>userId</b></td><td><b>role</b></td></tr>");
                            foreach (Instruccion.Instruccion instruccion in instrucciones)
                            {
                                pidm = 0; resultadoEnrolamiento = null;
                                if (instruccion.Parametro02.ToUpper() == "TEACHER")
                                {
                                    if (instruccion.Parametro03.ToUpper().Substring(0, 1) == "L")
                                    {
                                        Persona.Persona persona = Mdm.GetPersona(instruccion.Parametro03.ToUpper());
                                        if ((persona != null) && (persona.data != null))
                                            pidm = persona.data.attributes.claveIdentidad;
                                        if (pidm > 0)
                                            resultadoEnrolamiento = elumen.EnrolarProfesor(pidm.ToString(), instruccion.Parametro01);
                                        else
                                        {
                                            instruccion.ClaveEstatus = Configuracions.Error;
                                            instruccion.Observaciones = $"No fue posible obtener el PIDM de la cuenta {instruccion.Parametro03}";
                                            instruccion.ClaveTipoError = Configuracions.UsernameInvalido;
                                            resultado = DataAccess.UpdateInstruccion(instruccion);
                                            if (resultado != Configuracions.OpExitosa)
                                            {
                                                LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoXml, null);
                                            }
                                        }
                                    }
                                    else
                                        resultadoEnrolamiento = elumen.EnrolarProfesor(instruccion.Parametro03, instruccion.Parametro01);
                                    if (resultadoEnrolamiento != null && resultadoEnrolamiento[0] != "")
                                    {
                                        instruccion.ClaveEstatus = Configuracions.Terminada;
                                        instruccion.Observaciones = Configuracions.Instruccion;
                                        instruccion.ClaveTipoError = "";
                                        resultado = DataAccess.UpdateInstruccion(instruccion);
                                        if (resultado != Configuracions.OpExitosa)
                                        {
                                            LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoXml, null);
                                        }
                                    }
                                    else
                                    {
                                        instruccion.ClaveEstatus = Configuracions.Error;
                                        instruccion.Observaciones = resultadoEnrolamiento != null ? resultadoEnrolamiento[1] : "Unknown error occurred";
                                        instruccion.ClaveTipoError = "EnrolamientoInvalido";
                                        resultado = DataAccess.UpdateInstruccion(instruccion);
                                        if (resultado != Configuracions.OpExitosa)
                                        {
                                            LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoXml, null);
                                        }
                                    }
                                }
                                else
                                {
                                    bodyBuilder.Append($"<tr><td>{instruccion.Parametro01}</td><td>{instruccion.Parametro03}</td><td>{instruccion.Parametro02}</td></tr>");
                                    enviarCorreo = true;
                                }
                            }
                            bodyBuilder.Append($"</table><p>Favor de dar seguimiento incluyendo al solicitante ({solicitud.Correo}).</p>");
                            bodyBuilder.Append(Configuracions.HtmlBodyHabilitacion);
                            if (enviarCorreo)
                            {
                                if (Utilities.SendMail(Configuracions.MailFrom, Configuracions.MailMigracion + "," + solicitud.Correo, $"Solicitud.Solicitud de enrolamientos en Elumen.Elumen ({solicitud.IdSolicitud})", bodyBuilder.ToString()))
                                {
                                    LogHelper.LogError(string.Empty, string.Empty, $"Se envió el correo de enrolamientos en Elumen.Elumen de la solicitud {solicitud.IdSolicitud}", Configuracions.GeneraArchivoXml, null);
                                    //Actualizar estatus instrucciones
                                    resultado = DataAccess.UpdateInstruccionPorSolicitud(Configuracions.Terminada, "La instrucción se procesó exitosamente (el seguimiento de los enrolamientos se llevará por correo)", solicitud.IdSolicitud, "", Configuracions.Validacion);
                                    if (resultado != Configuracions.OpExitosa)
                                        LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de las instrucciones de la solicitud {solicitud.IdSolicitud} - {resultado}", Configuracions.GeneraArchivoXml, null);
                                }
                                else
                                    LogHelper.LogError(string.Empty, string.Empty, $"Error al enviar el correo de enrolamientos en Elumen.Elumen de la solicitud {solicitud.IdSolicitud}", Configuracions.GeneraArchivoXml, null);
                            }
                            //Actualizar estatus solicitud
                            resultado = DataAccess.UpdateSolicitud(solicitud.IdSolicitud, Configuracions.Terminada, "La solicitud se procesó exitosamente", "");
                            if (resultado == Configuracions.OpExitosa)
                                EnviarNotificacion(solicitud.IdSolicitud);
                            else
                                LogHelper.LogError(string.Empty, string.Empty, $"{Configuracions.ErrorActualizarEstatus} {solicitud.IdSolicitud} - {resultado}", Configuracions.GeneraArchivoXml, null);
                            break;
                        case 4: //ABC de cuentas genéricas
                            writer = XmlWriter.Create(pathFile, settings);
                            writer.WriteStartDocument(true);
                            writer.WriteStartElement("eLumenISRS");
                            writer.WriteStartElement("personTable");
                            foreach (Instruccion.Instruccion instruccion in instrucciones)
                            {
                                writer.WriteStartElement("person");
                                writer.WriteStartElement("techId");
                                writer.WriteValue(instruccion.Parametro03);
                                writer.WriteEndElement();
                                writer.WriteStartElement("fName");
                                writer.WriteValue(instruccion.Parametro05);
                                writer.WriteEndElement();
                                writer.WriteStartElement("lName");
                                writer.WriteValue(instruccion.Parametro06);
                                writer.WriteEndElement();
                                writer.WriteStartElement("email_addr");
                                writer.WriteValue(instruccion.Parametro07);
                                writer.WriteEndElement();
                                writer.WriteStartElement("loginId");
                                writer.WriteValue(instruccion.Parametro03);
                                writer.WriteEndElement();
                                writer.WriteStartElement("isStudnt");
                                writer.WriteValue("Y");
                                writer.WriteEndElement();
                                writer.WriteStartElement("isFaculty");
                                writer.WriteValue("Y");
                                writer.WriteEndElement();
                                writer.WriteEndElement();
                                writer.Flush();

                                instruccion.ClaveEstatus = Configuracions.Archivo;
                                instruccion.Observaciones = Configuracions.InstruccionValida;
                                instruccion.Archivo = fileName;
                                instruccion.ClaveTipoError = "";
                                resultado = DataAccess.UpdateInstruccion(instruccion);
                                if (resultado != Configuracions.OpExitosa)
                                {
                                    LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoXml, null);
                                }
                            }
                            writer.WriteEndElement();
                            writer.WriteEndElement();
                            writer.Close();
                            break;
                        case 20: //Desenrolar usuario
                            bodyBuilder.Append(Configuracions.HtmlBody);
                            bodyBuilder.Append("<p>Se solicita realizar los siguientes desenrolamientos en Elumen:</p><table border=\"1\" cellpadding=\"5\">");
                            bodyBuilder.Append("<tr><td><b>courseId</b></td><td><b>userId</b></td></tr>");
                            foreach (Instruccion.Instruccion instruccion in instrucciones)
                            {
                                bodyBuilder.Append($"<tr><td>{instruccion.Parametro01}</td><td>{instruccion.Parametro02}</td></tr>");
                            }
                            bodyBuilder.Append($"</table><p>Favor de dar seguimiento incluyendo al solicitante ({solicitud.Correo}).</p>");
                            bodyBuilder.Append(Configuracions.HtmlBodyHabilitacion);
                            if (Utilities.SendMail(Configuracions.MailFrom, Configuracions.MailMigracion + "," + solicitud.Correo, $"Solicitud.Solicitud de desenrolamientos en Elumen.Elumen ({solicitud.IdSolicitud})", bodyBuilder.ToString()))
                            {
                                LogHelper.LogError(string.Empty, string.Empty, $"Se envió el correo de desenrolamientos en Elumen.Elumen de la solicitud {solicitud.IdSolicitud}", Configuracions.GeneraArchivoXml, null);
                                //Actualizar estatus instrucciones
                                resultado = DataAccess.UpdateInstruccionPorSolicitud(Configuracions.Terminada, "La instrucción se procesó exitosamente (el seguimiento de los desenrolamientos se llevará por correo)", solicitud.IdSolicitud, "", Configuracions.Validacion);
                                if (resultado != Configuracions.OpExitosa)
                                {
                                    LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de las instrucciones de la solicitud {solicitud.IdSolicitud} - {resultado}", Configuracions.GeneraArchivoXml, null);
                                }
                                //Actualizar estatus solicitud
                                resultado = DataAccess.UpdateSolicitud(solicitud.IdSolicitud, Configuracions.Terminada, "La solicitud se procesó exitosamente (el seguimiento de los desenrolamientos se llevará por correo)", "");
                                if (resultado == Configuracions.OpExitosa)
                                {
                                    EnviarNotificacion(solicitud.IdSolicitud);
                                }
                                else
                                {
                                    LogHelper.LogError(string.Empty, string.Empty, $"{Configuracions.ErrorActualizarEstatus} {solicitud.IdSolicitud} - {resultado}", Configuracions.GeneraArchivoXml, null);
                                }
                            }
                            else
                            {
                                LogHelper.LogError(string.Empty, string.Empty, $"Error al enviar el correo de desenrolamientos en Elumen.Elumen de la solicitud {solicitud.IdSolicitud}", Configuracions.GeneraArchivoXml, null);
                            }
                            break;
                        case 21: //Cuentas institucionales
                            string nombre; string paterno; string materno; string correo;
                            writer = XmlWriter.Create(pathFile, settings);
                            writer.WriteStartDocument(true);
                            writer.WriteStartElement("eLumenISRS");
                            writer.WriteStartElement("personTable");
                            foreach (Instruccion.Instruccion instruccion in instrucciones)
                            {
                                correo = "";
                                Persona.Persona persona = Mdm.GetPersona(instruccion.Parametro01.ToUpper());
                                if ((persona != null) && (persona.data != null))
                                {
                                    nombre = persona.data.attributes.nombre;
                                    paterno = persona.data.attributes.apellidoPaterno;
                                    materno = persona.data.attributes.apellidoMaterno;
                                    pidm = persona.data.attributes.claveIdentidad;
                                    if (pidm > 0)
                                    {
                                        if (persona.included != null)
                                        {
                                            string inicial = instruccion.Parametro01.ToUpper().Substring(0, 1);
                                            string tipo = ObtenerTipoCorreo(inicial);
                                            for (int i = 0; i < persona.included.Length; i++)
                                            {
                                                if ((persona.included[i].type == "correos - electronicos") && (persona.included[i].attributes.claveTipoCorreoElectronico == tipo) && persona.included[i].attributes.indicadorEstatusActivo)
                                                    correo = persona.included[i].attributes.correoElectronico;
                                            }
                                        }
                                        writer.WriteStartElement("person");
                                        writer.WriteStartElement("techId");
                                        writer.WriteValue(pidm);
                                        writer.WriteEndElement();
                                        writer.WriteStartElement("fName");
                                        writer.WriteValue(nombre);
                                        writer.WriteEndElement();
                                        writer.WriteStartElement("lName");
                                        writer.WriteValue($"{paterno} {materno}");
                                        writer.WriteEndElement();
                                        writer.WriteStartElement("email_addr");
                                        writer.WriteValue(correo);
                                        writer.WriteEndElement();
                                        writer.WriteStartElement("loginId");
                                        writer.WriteValue(instruccion.Parametro01.ToUpper());
                                        writer.WriteEndElement();
                                        writer.WriteStartElement("isStudnt");
                                        if (instruccion.Parametro01.ToUpper().Substring(0, 1) == "A")
                                            writer.WriteValue("Y");
                                        else
                                            writer.WriteValue("N");
                                        writer.WriteEndElement();
                                        writer.WriteStartElement("isFaculty");
                                        if (instruccion.Parametro01.ToUpper().Substring(0, 1) == "L")
                                            writer.WriteValue("Y");
                                        else
                                            writer.WriteValue("N");
                                        writer.WriteEndElement();
                                        writer.WriteEndElement();
                                        writer.Flush();

                                        instruccion.ClaveEstatus = Configuracions.Archivo;
                                        instruccion.Observaciones = Configuracions.InstruccionValida;
                                        instruccion.Archivo = fileName;
                                        instruccion.ClaveTipoError = "";
                                        resultado = DataAccess.UpdateInstruccion(instruccion);
                                        if (resultado != Configuracions.OpExitosa)
                                        {
                                            LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoXml, null);
                                        }
                                    }
                                    else
                                    {
                                        instruccion.ClaveEstatus = Configuracions.Error;
                                        instruccion.Observaciones = $"No fue posible obtener el PIDM de la cuenta institucional {instruccion.Parametro01}";
                                        instruccion.ClaveTipoError = Configuracions.UsernameInvalido;
                                        resultado = DataAccess.UpdateInstruccion(instruccion);
                                        if (resultado != Configuracions.OpExitosa)
                                        {
                                            LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoXml, null);
                                        }
                                    }
                                }
                                else
                                {
                                    instruccion.ClaveEstatus = Configuracions.Error;
                                    instruccion.Observaciones = $"La cuenta institucional {instruccion.Parametro01} no es válida";
                                    instruccion.ClaveTipoError = Configuracions.UsernameInvalido;
                                    resultado = DataAccess.UpdateInstruccion(instruccion);
                                    if (resultado != Configuracions.OpExitosa)
                                    {
                                        LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", Configuracions.GeneraArchivoXml, null);
                                    }
                                }
                            }
                            writer.WriteEndElement();
                            writer.WriteEndElement();
                            writer.Close();
                            break;
                        default:
                            throw new InvalidOperationException(Configuracions.InvalidAction);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al generar el archivo XML {fileName}", Configuracions.GeneraArchivoXml, ex);
                return false;
            }
        }

        private static bool GeneraArchivoTipoBXML(Solicitud.Solicitud solicitud, string fileName)
        {
            StringBuilder bodyBuilder = new StringBuilder();
            string resultado;
            try
            {
                ArrayList instrucciones = DataAccess.GetInstruccionesPorSolicitud(solicitud.IdSolicitud, Configuracions.Validacion);

                bodyBuilder.Append(Configuracions.HtmlBody);
                bodyBuilder.Append("<p>Se solicita eliminar las siguientes cuentas en Elumen:</p><table border=\"1\" cellpadding=\"5\">");
                bodyBuilder.Append("<tr><td><b>userId</b></td></tr>");
                foreach (Instruccion.Instruccion instruccion in instrucciones)
                {
                    bodyBuilder.Append($"<tr><td>{instruccion.Parametro11}</td></tr>");
                }
                bodyBuilder.Append($"</table><p>Favor de dar seguimiento incluyendo al solicitante ({solicitud.Correo}).</p>");
                bodyBuilder.Append(Configuracions.HtmlBodyHabilitacion);
                if (Utilities.SendMail(Configuracions.MailFrom, Configuracions.MailMigracion + "," + solicitud.Correo, $"Solicitud.Solicitud de baja de cuentas en Elumen.Elumen ({solicitud.IdSolicitud})", bodyBuilder.ToString()))
                {
                    LogHelper.LogError(string.Empty, string.Empty, $"Se envió el correo de baja de cuentas en Elumen.Elumen de la solicitud {solicitud.IdSolicitud}", Configuracions.GeneraArchivoTipoBxml, null);
                    //Actualizar estatus instrucciones
                    resultado = DataAccess.UpdateInstruccionPorSolicitud(Configuracions.Terminada, "La instrucción se procesó exitosamente (el seguimiento de la baja de cuentas se llevará por correo)", solicitud.IdSolicitud, "", Configuracions.Validacion);
                    if (resultado != Configuracions.OpExitosa)
                    {
                        LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de las instrucciones de la solicitud {solicitud.IdSolicitud} - {resultado}", Configuracions.GeneraArchivoTipoBxml, null);
                    }
                    //Actualizar estatus solicitud
                    resultado = DataAccess.UpdateSolicitud(solicitud.IdSolicitud, Configuracions.Terminada, "La solicitud se procesó exitosamente (el seguimiento de la baja de cuentas se llevará por correo)", "");
                    if (resultado == Configuracions.OpExitosa)
                    {
                        EnviarNotificacion(solicitud.IdSolicitud);
                    }
                    else
                    {
                        LogHelper.LogError(string.Empty, string.Empty, $"{Configuracions.ErrorActualizarEstatus} {solicitud.IdSolicitud} - {resultado}", Configuracions.GeneraArchivoTipoBxml, null);
                    }
                }
                else
                {
                    LogHelper.LogError(string.Empty, string.Empty, $"Error al enviar el correo de baja de cuentas en Elumen.Elumen de la solicitud {solicitud.IdSolicitud}", Configuracions.GeneraArchivoTipoBxml, null);
                }

                return true;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al generar el archivo XML tipo B {fileName}", Configuracions.GeneraArchivoTipoBxml, ex);
                return false;
            }
        }

        private static bool GeneraArchivoTipoCXML(Solicitud.Solicitud solicitud, string fileName)
        {
            string resultado = "";
            string pathFile = Configuracions.PathArchivosGenerados + fileName;
            XmlWriterSettings settings = new XmlWriterSettings
            {
                Indent = true,
                NewLineOnAttributes = true,
                Encoding = Encoding.GetEncoding("UTF-8")
            };
            XmlWriter writer = null;
            try
            {
                ArrayList instrucciones = DataAccess.GetInstruccionesPorSolicitud(solicitud.IdSolicitud, Configuracions.Validacion);
                if ((instrucciones != null) && (instrucciones.Count > 0))
                {
                    writer = XmlWriter.Create(pathFile, settings);
                    writer.WriteStartDocument(true);
                    writer.WriteStartElement("eLumenISRS");
                    writer.WriteStartElement("personTable");
                    foreach (Instruccion.Instruccion instruccion in instrucciones)
                    {
                        writer.WriteStartElement("person");
                        writer.WriteStartElement("techId");
                        writer.WriteValue(instruccion.Parametro11);
                        writer.WriteEndElement();
                        writer.WriteStartElement("loginId");
                        writer.WriteValue(instruccion.Parametro11);
                        writer.WriteEndElement();
                        if (instruccion.Parametro05 != "")
                        {
                            writer.WriteStartElement("fName");
                            writer.WriteValue(instruccion.Parametro05);
                            writer.WriteEndElement();
                        }
                        if (instruccion.Parametro06 != "")
                        {
                            writer.WriteStartElement("lName");
                            writer.WriteValue(instruccion.Parametro06);
                            writer.WriteEndElement();
                        }
                        if (instruccion.Parametro07 != "")
                        {
                            writer.WriteStartElement("email_addr");
                            writer.WriteValue(instruccion.Parametro07);
                            writer.WriteEndElement();
                        }
                        writer.WriteStartElement("isStudnt");
                        writer.WriteValue("Y");
                        writer.WriteEndElement();
                        writer.WriteStartElement("isFaculty");
                        writer.WriteValue("Y");
                        writer.WriteEndElement();
                        writer.WriteEndElement();

                        instruccion.ClaveEstatus = Configuracions.Archivo;
                        instruccion.Observaciones = Configuracions.InstruccionValida;
                        instruccion.Archivo = fileName;
                        instruccion.ClaveTipoError = "";
                        resultado = DataAccess.UpdateInstruccion(instruccion);
                        if (resultado != Configuracions.OpExitosa)
                        {
                            LogHelper.LogError(string.Empty, string.Empty, $"Error al actualizar el estatus de la instrucción {instruccion.IdInstruccion} - {resultado}", "GeneraArchivoTipoCXML", null);
                        }
                    }
                    writer.WriteEndElement();
                    writer.WriteEndElement();
                    writer.Flush();
                }
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al generar el archivo XML {fileName}", "GeneraArchivoTipoCXML", ex);
                return false;
            }
            finally
            {
                writer?.Close();
            }
        }
    }
}