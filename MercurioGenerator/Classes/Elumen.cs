using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Configuration;
using System.Threading.Tasks;
using Newtonsoft.Json;
using MercurioGenerator.Classes;

namespace Classes.Elumen
{
    public class Elumen
    {
        private Token.Token token = new Token.Token();

        public string[] EnrolarProfesor(string personTechId, string sectionId)
        {
            string[] resultado = CreateFacultyEnrollment(personTechId, sectionId).Result;
            return resultado;
        }

        private async Task<string[]> CreateFacultyEnrollment(string personTechId, string sectionId)
        {
            string[] resultado = new string[2];
            try
            {
                if (token.data == null)
                    token = await Authorize();
                HttpClient client = new HttpClient
                {
                    MaxResponseContentBufferSize = 1024000
                };
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.data.token);
                Uri endpoint = new Uri(ConfigurationManager.AppSettings["HostNameElumen"] + ConfigurationManager.AppSettings["FacultyEnrollmentPath"]);
                FacultyEnrollment.FacultyEnrollmentBody facultyEnrollmentBody = new FacultyEnrollment.FacultyEnrollmentBody
                {
                    personTechId = personTechId,
                    sectionId = sectionId
                };
                string enrolamiento = JsonConvert.SerializeObject(facultyEnrollmentBody);
                HttpContent body = new StringContent(enrolamiento, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(endpoint, body).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string contenido = await response.Content.ReadAsStringAsync();
                    FacultyEnrollment.FacultyEnrollment facultyEnrollment = JsonConvert.DeserializeObject<FacultyEnrollment.FacultyEnrollment>(contenido);
                    resultado[0] = facultyEnrollment.data.id;
                    resultado[1] = "";
                }
                else
                {
                    string contenido = await response.Content.ReadAsStringAsync();
                    if (contenido.Contains("path"))
                    {
                        ErrorElumen.ErrorElumen1 error1 = JsonConvert.DeserializeObject<ErrorElumen.ErrorElumen1>(contenido);
                        if (error1.error != null)
                        {
                            LogHelper.LogError(string.Empty, string.Empty,$"Error al enrolar al profesor {personTechId} en la sección {sectionId} en Elumen - {error1.error.description[0].message}", Configuracions.Configuracions.CreateFacultyEnrollment, null);
                            resultado[0] = "";
                            resultado[1] = error1.error.description[0].message;
                        }
                        else
                        {
                            LogHelper.LogError(string.Empty, string.Empty,$"Error al enrolar al profesor {personTechId} en la sección {sectionId} en Elumen - No se recibió el mensaje de error", Configuracions.Configuracions.CreateFacultyEnrollment, null);
                            resultado[0] = "";
                            resultado[1] = $"Error al enrolar al profesor {personTechId} en la sección {sectionId} en Elumen";
                        }
                    }
                    else
                    {
                        ErrorElumen.ErrorElumen2 error2 = JsonConvert.DeserializeObject<ErrorElumen.ErrorElumen2>(contenido);
                        if (error2.error != null)
                        {
                            LogHelper.LogError(string.Empty, string.Empty,$"Error al enrolar al profesor {personTechId} en la sección {sectionId} en Elumen - {error2.error.description}", Configuracions.Configuracions.CreateFacultyEnrollment, null);
                            resultado[0] = "";
                            resultado[1] = error2.error.description;
                        }
                        else
                        {
                            LogHelper.LogError(string.Empty, string.Empty,$"Error al enrolar al profesor {personTechId} en la sección {sectionId} en Elumen - No se recibió el mensaje de error", Configuracions.Configuracions.CreateFacultyEnrollment, null);
                            resultado[0] = "";
                            resultado[1] = $"Error al enrolar al profesor {personTechId} en la sección {sectionId} en Elumen";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,$"Error al enrolar al profesor {personTechId} en la sección {sectionId} en Elumen", Configuracions.Configuracions.CreateFacultyEnrollment, ex);
                resultado[0] = "";
                resultado[1] = $"Error al enrolar al profesor {personTechId} en la sección {sectionId} en Elumen";
            }
            return resultado;
        }

        public async Task<Token.Token> Authorize()
        {
            try
            {
                Uri endpoint = new Uri(ConfigurationManager.AppSettings["HostNameElumen"] + ConfigurationManager.AppSettings["AuthPath"]);
                Auth.Auth auth = new Auth.Auth
                {
                    clientId = ConfigurationManager.AppSettings["ClientID"],
                    apiKey = ConfigurationManager.AppSettings["APIKey"]
                };
                string credenciales = JsonConvert.SerializeObject(auth);
                HttpContent body = new StringContent(credenciales, Encoding.UTF8, "application/json");
                HttpClient client = new HttpClient();
                HttpResponseMessage response = await client.PostAsync(endpoint, body).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    token = JsonConvert.DeserializeObject<Token.Token>(content);
                }
                else
                {
                    string contenido = await response.Content.ReadAsStringAsync();
                    if (contenido.Contains("path"))
                    {
                        ErrorElumen.ErrorElumen1 error1 = JsonConvert.DeserializeObject<ErrorElumen.ErrorElumen1>(contenido);
                        if (error1.error != null)
                            LogHelper.LogError(string.Empty, string.Empty,$"Error al autenticar en Elumen - {error1.error.description[0].message}", Configuracions.Configuracions.Authorize, null);
                        else
                            LogHelper.LogError(string.Empty, string.Empty,$"Error al autenticar en Elumen - No se recibió el mensaje de error", Configuracions.Configuracions.Authorize, null);
                    }
                    else
                    {
                        ErrorElumen.ErrorElumen2 error2 = JsonConvert.DeserializeObject<ErrorElumen.ErrorElumen2>(contenido);
                        if (error2.error != null)
                            LogHelper.LogError(string.Empty, string.Empty,$"Error al autenticar en Elumen - {error2.error.description}", Configuracions.Configuracions.Authorize, null);
                        else
                            LogHelper.LogError(string.Empty, string.Empty,$"Error al autenticar en Elumen - No se recibió el mensaje de error", Configuracions.Configuracions.Authorize, null);
                    }
                }
            }
            catch (AggregateException agEx)
            {
                LogHelper.LogError(string.Empty, string.Empty,$"Error al autenticar en Elumen - {agEx.Message}", Configuracions.Configuracions.Authorize, agEx.InnerException);
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,"Error al autenticar en Elumen", Configuracions.Configuracions.Authorize, ex);
            }
            return token;
        }
    }
}
