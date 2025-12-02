using System;
using System.Collections.Generic;
using System.Configuration;

namespace Classes.Tracker
{
    public interface IFileWriter
    {
        void AppendText(string path, string content);
    }

    public class FileWriter : IFileWriter
    {
        public void AppendText(string path, string content)
        {
            using (var writer = System.IO.File.AppendText(path))
            {
                writer.WriteLine(content);
            }
        }
    }

    public static class Logger
    {
        private static readonly string logPath = ConfigurationManager.AppSettings["PathLog"];

        public static void RegisterLog(string mensaje, string accion, Exception ex, IFileWriter fileWriter = null)
        {
            try
            {
                if (fileWriter == null)
                {
                    fileWriter = new FileWriter();
                }

                string logFile = System.IO.Path.Combine(logPath, $"MercurioGenerator-{DateTime.Now:yyyyMMdd}.log");
                var logContent = new List<string>
            {
                "****************************************************************",
                $"Fecha: {DateTime.Now:dd-MMM-yyyy hh:mm:ss tt}",
                $"Accion: {accion}",
                $"Mensaje: {mensaje}"
            };

                if (ex != null)
                {
                    logContent.Add($"Error: {ex}");
                }

                fileWriter.AppendText(logFile, string.Join(Environment.NewLine, logContent));
            }
            catch (Exception logEx)
            {
                // Manejar el error de logging (opcionalmente puedes agregar una notificación o escribir en un log alternativo)
                Console.Error.WriteLine($"Error al registrar log: {logEx.Message}");
            }
        }
    }
}