using System;
using System.Net;
using System.Net.Mail;
using System.Configuration;
using MercurioGenerator.Classes;

namespace Classes.Utilities
{
    public static class Utilities
    {
        public static bool SendMail(string from, string to, string subject, string message)
        {
            try
            {
                bool requiereAutenticacion = Convert.ToBoolean(ConfigurationManager.AppSettings["MailRequiereAutenticacion"]);
                SmtpClient mailClient = new SmtpClient(ConfigurationManager.AppSettings["MailHost"], Convert.ToInt32(ConfigurationManager.AppSettings["MailPort"]));
                if (requiereAutenticacion)
                {
                    NetworkCredential mailAuthentication = new NetworkCredential(ConfigurationManager.AppSettings["MailCuenta"], ConfigurationManager.AppSettings["MailPassword"]);
                    mailClient.UseDefaultCredentials = false;
                    mailClient.Credentials = mailAuthentication;
                }
                mailClient.EnableSsl = true;
                MailMessage nuevoMail = new MailMessage(from, to, subject, message);
                nuevoMail.ReplyToList.Add(ConfigurationManager.AppSettings["MailReplay"]);
                nuevoMail.IsBodyHtml = true;
                mailClient.Send(nuevoMail);
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,$"Error al enviar correo {subject} a {to} con el body {message}", "SendMail", ex);
                return false;
            }
        }
    }

}
