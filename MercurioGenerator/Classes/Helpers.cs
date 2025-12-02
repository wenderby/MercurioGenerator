using Classes.Configuracions;
using Classes.Tracker;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static Classes.Canvas.Canvas;

namespace MercurioGenerator.Classes
{
    public static class AuthHelper
    {
        public static string GetAuthData(string key, string secret)
        {
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(secret))
                throw new ArgumentException("Key or secret cannot be null or empty.");
            return $"{key}:{secret}";
        }
    }

    public static class UriHelper
    {
        public static Uri BuildEndpointUri(string baseUrl, string userId, string resource)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new ArgumentException("Base URL cannot be null or empty.", nameof(baseUrl));
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));
            if (string.IsNullOrWhiteSpace(resource))
                throw new ArgumentException("Resource cannot be null or empty.", nameof(resource));

            return new Uri($"{baseUrl}/{userId}/{resource}");
        }
    }

    public static class JsonHelper
    {
        public static T Deserialize<T>(string jsonContent)
        {
            if (string.IsNullOrWhiteSpace(jsonContent))
                throw new ArgumentException("JSON content cannot be null or empty.", nameof(jsonContent));

            return JsonConvert.DeserializeObject<T>(jsonContent);
        }
    }

    public static class LogHelper
    {
        public static void LogError(string code, string title, string detail, string methodName, Exception ex = null)
        {
            string message = $"Error - {code}|{title}|{detail}";
            Logger.RegisterLog(message, methodName, ex);
        }
    }

    public static class BuildHelper
    {
        public static string BuildCopiasPath(string cursoOrigen, string cursoDestino)
        {
            string copiasPathTemplate = ConfigurationManager.AppSettings["CopiasPath"];
            if (string.IsNullOrWhiteSpace(copiasPathTemplate))
                throw new InvalidOperationException("El template de CopiasPath no está configurado.");

            return copiasPathTemplate
                .Replace(":curso_destino", Configuracions.SisCourseId + cursoDestino)
                .Replace(":curso_origen", Configuracions.SisCourseId + cursoOrigen);
        }
    }

    public static class GeneralHelper
    {
        public static string BuildUserPath(string userIdentifier)
        {
            string userPathTemplate = ConfigurationManager.AppSettings["UserPath"];
            if (string.IsNullOrWhiteSpace(userPathTemplate))
                throw new InvalidOperationException("El template del UserPath no está configurado.");

            return userPathTemplate.Replace(Configuracions.UserId, userIdentifier);
        }

        public static async Task<HttpResponseMessage> SendHttpRequestAsync(HttpClient client, Uri uri)
        {
            HttpResponseMessage response = await client.GetAsync(uri).ConfigureAwait(false);
            ApiErrorHandler.EnsureSuccessResponse(response, uri.ToString());
            return response;
        }

        public static string BuildUserPathCanvas(string username)
        {
            string userPathTemplate = ConfigurationManager.AppSettings["UserPathCanvas"];
            if (string.IsNullOrWhiteSpace(userPathTemplate))
                throw new InvalidOperationException("El template del UserPathCanvas no está configurado.");

            return userPathTemplate.Replace(Configuracions.UserId, $"sis_login_id:{username}");
        }

        public static async Task<T> FetchFromApiAsync<T>(string url)
        {
            HttpResponseMessage response = await HttpClientFactory.GetClient().GetAsync(new Uri(url)).ConfigureAwait(false);
            ApiErrorHandler.EnsureSuccessResponse(response, url);
            string content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return JsonHelper.Deserialize<T>(content);
        }

        public static bool EvaluaDato(ICollection collection)
        {
            return (collection != null) && (collection.Count > 0);
        }
    }

    public static class ApiErrorHandler
    {
        public static void EnsureSuccessResponse(HttpResponseMessage response, string uri)
        {
            if (!response.IsSuccessStatusCode)
            {
                string content = response.Content.ReadAsStringAsync().Result; // Sincronizar para evitar await aquí
                LogHelper.LogError(string.Empty, string.Empty, $"Error al realizar la solicitud HTTP para {uri}", "EnsureSuccessResponse", null);
                HandleApiErrors(content);
            }
        }

        public static void HandleApiErrors(string content)
        {
            var errors = JsonHelper.Deserialize<Errors.Errors>(content);
            if (errors?.errors == null || errors.errors.Length == 0)
                return;

            StringBuilder errorMessages = new StringBuilder();
            foreach (var error in errors.errors)
            {
                errorMessages.Append($"{error.message}|");
            }

            string finalErrorMessage = errorMessages.ToString().TrimEnd('|');
            if (finalErrorMessage != "The specified resource does not exist.")
                throw new ArgumentException(finalErrorMessage);
        }
    }
}
