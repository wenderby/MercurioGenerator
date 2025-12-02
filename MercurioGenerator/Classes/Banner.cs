using System;
using System.Text;
using Newtonsoft.Json;
using System.Net;
using System.IO;
using Classes.Tracker;
using MercurioGenerator.Classes;
using System.Net.NetworkInformation;

namespace Classes.Banner
{
    public static class Banner
    {
        public static Identificadores.Identificadores GetIdentificadores(string userID)
        {
            string authData = AuthHelper.GetAuthData(Configuracions.Configuracions.KeyIdentificadores, Configuracions.Configuracions.SecretIdentificadores);
            string authHeaderValue = Convert.ToBase64String(Encoding.UTF8.GetBytes(authData));
            Uri endpoint = UriHelper.BuildEndpointUri(Configuracions.Configuracions.HostIdentificadores, userID, "identificadores");

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(endpoint);
                request.Headers.Add("Authorization", string.Format("Basic {0}", authHeaderValue));
                request.ContentType = "application/vnd.api+json";
                request.Method = "GET";

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                StreamReader reader = new StreamReader(response.GetResponseStream());
                string content = reader.ReadToEnd();
                Identificadores.Identificadores identificadores = JsonHelper.Deserialize<Identificadores.Identificadores>(content);

                if (identificadores.data == null)
                {
                    Identificadores.ErroresIdentificador errores = JsonHelper.Deserialize<Identificadores.ErroresIdentificador>(content);
                    LogHelper.LogError(string.Empty, string.Empty,$"Error - {errores.errors.item.code}|{errores.errors.item.title}|{errores.errors.item.datail}", "GetIdentificadores", null);
                }
                return identificadores;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,"Error al obtener los identificadores de {userID} de Banner", "GetIdentificadores", ex);
                return new Identificadores.Identificadores();
            }
        }

        public static Identificadores.Identificadores GetIdentificadoresTecmilenio(string userID)
        {
            string authData = AuthHelper.GetAuthData(Configuracions.Configuracions.KeyIdentificadoresTecmilenio, Configuracions.Configuracions.SecretIdentificadoresTecmilenio);
            string authHeaderValue = Convert.ToBase64String(Encoding.UTF8.GetBytes(authData));
            Uri endpoint = new Uri($"{Configuracions.Configuracions.HostIdentificadoresTecmilenio}/{userID}/identificadores");

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(endpoint);
                request.Headers.Add("Authorization", string.Format("Basic {0}", authHeaderValue));
                request.Accept = "application/vnd.api+json";
                request.Method = "GET";

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                StreamReader reader = new StreamReader(response.GetResponseStream());
                string content = reader.ReadToEnd();
                Identificadores.Identificadores identificadores = JsonHelper.Deserialize<Identificadores.Identificadores>(content);

                if (identificadores.data == null)
                {
                    Identificadores.ErroresIdentificador errores = JsonHelper.Deserialize<Identificadores.ErroresIdentificador>(content);
                    LogHelper.LogError(string.Empty, string.Empty,$"Error - {errores.errors.item.code}|{errores.errors.item.title}|{errores.errors.item.datail}", "GetIdentificadoresTecmilenio", null);
                }
                return identificadores;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,$"Error al obtener los identificadores de {userID} de Banner Tecmilenio", "GetIdentificadoresTecmilenio", ex);
                return new Identificadores.Identificadores();
            }
        }

        public static Correos.Correos GetCorreos(string userID, string tipo)
        {
            Uri endpoint = UriHelper.BuildEndpointUri(Configuracions.Configuracions.HostCorreos, userID, "correo?tipoCorreo={tipo}&soloActivo=true&soloPreferido=false");

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(endpoint);
                request.ContentType = "application/vnd.api+json";
                request.Method = "GET";

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                StreamReader reader = new StreamReader(response.GetResponseStream());
                string content = reader.ReadToEnd();
                Correos.Correos correos = JsonHelper.Deserialize<Correos.Correos>(content);

                if (correos.data == null)
                {
                    Correos.ErroresCorreo errores = JsonHelper.Deserialize<Correos.ErroresCorreo>(content);
                    for (int i = 0; i < errores.errors.Length; i++)
                    {
                        LogHelper.LogError(string.Empty, string.Empty,$"Error - {errores.errors[i].code}|{errores.errors[i].title}|{errores.errors[i].detail}", "GetCorreos", null);
                    }
                }
                return correos;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,$"Error al obtener los correos de {userID} de Banner", "GetCorreos", ex);
                return new Correos.Correos();
            }
        }
    }
}