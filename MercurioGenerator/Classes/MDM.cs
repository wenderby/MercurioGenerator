using System;
using System.Net.Http;
using System.Configuration;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Specialized;
using static Persona.Persona;
using System.Text;
using MercurioGenerator.Classes;

namespace Classes.Mdm
{
    public static class Mdm
    {
        public static Persona.Persona GetPersona(string userID)
        {
            Persona.Persona persona = GetPerson(userID).Result;
            return persona;
        }

        private static async Task<Persona.Persona> GetPerson(string userID)
        {
            Persona.Persona persona = new Persona.Persona();
            try
            {
                NameValueCollection appSettings = ConfigurationManager.AppSettings;
                Uri uri = null;
                Apic.Apic apic = new Apic.Apic();
                switch (userID.Substring(0, 1))
                {
                    case "L":
                        uri = new Uri($"{appSettings.Get("Base")}{appSettings.Get("AfiliacionColaborador").Replace(":nomina", userID)}");
                        break;
                    case "A":
                        uri = new Uri($"{appSettings.Get("Base")}{appSettings.Get("AfiliacionAlumno").Replace(":matricula", userID)}");
                        break;
                    case "@":
                        uri = new Uri($"{appSettings.Get("Base")}{appSettings.Get("IdentificadorIdentidad").Replace(":arroba", userID)}");
                        break;
                }
                await apic.GetToken();
                HttpClient client = apic.GetClient();
                HttpResponseMessage response = await client.GetAsync(uri);
                if (response.ReasonPhrase == "Unauthorized")
                {
                    await apic.GetToken();
                    client = apic.GetClient();
                    response = await client.GetAsync(uri);
                    if (response.ReasonPhrase == "Unauthorized")
                    {
                        LogHelper.LogError(string.Empty, string.Empty,$"Error al autenticar en APIC para obtener los datos de la persona {userID} en MDM", "GetPerson", null);
                        return null;
                    }
                }
                if (response.IsSuccessStatusCode)
                {
                    string contenido = await response.Content.ReadAsStringAsync();
                    persona = JsonConvert.DeserializeObject<Persona.Persona>(contenido);
                }
                else
                {
                    string contenido = await response.Content.ReadAsStringAsync();
                    ErroresPersona errors = JsonConvert.DeserializeObject<ErroresPersona>(contenido);
                    if ((errors.errors != null) && (errors.errors.Length > 0))
                    {
                        StringBuilder errores = new StringBuilder();
                        foreach (ErrorPersona error in errors.errors)
                        {
                            errores.Append($"{error.id}-{error.title}-{error.status}-{error.detail}-{error.source}|");
                        }
                        throw new ArgumentException(errores.ToString(0, errores.Length - 1));
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,$"Error al obtener los datos de la persona {userID} en MDM", "GetPerson", ex);
            }
            return persona;
        }
    }

}