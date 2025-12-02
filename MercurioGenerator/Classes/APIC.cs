using MercurioGenerator.Classes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Classes.Apic
{
    public class Apic
    {
        private string OAuth;
        private string JWT;
        public string status { get; set; }

        HttpClient _client = HttpClientFactory.GetClient();

        public async Task GetToken()
        {
            try
            {
                NameValueCollection appSettings = ConfigurationManager.AppSettings;
                HttpClient client = new HttpClient();
                Dictionary<string, string> dictionary = new Dictionary<string, string>
                                                    {
                                                        {"client_id", appSettings.Get("client_id")},
                                                        {"client_secret", appSettings.Get("client_secret")},
                                                        {"grant_type", appSettings.Get("grant_type")},
                                                        {"scope", appSettings.Get("scope")},
                                                    };

                HttpResponseMessage response = await client.PostAsync($"{appSettings.Get("OAUTH")}", new FormUrlEncodedContent(dictionary));
                string contenido = await response.Content.ReadAsStringAsync();
                OAuth oauth = JsonConvert.DeserializeObject<OAuth>(contenido);

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(appSettings.Get("Accept")));
                client.DefaultRequestHeaders.Add("aud-claim", appSettings.Get("aud-claim"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", oauth.access_token);
                client.DefaultRequestHeaders.Add("iss-claim", appSettings.Get("iss-claim"));
                client.DefaultRequestHeaders.Add("sub-claim", appSettings.Get("sub-claim"));

                response = await client.PostAsync($"{appSettings.Get("Base")}{appSettings.Get("JWT")}", new FormUrlEncodedContent(dictionary));
                contenido = await response.Content.ReadAsStringAsync();
                status = response.StatusCode.ToString();

                TokenApic TokenApic = JsonConvert.DeserializeObject<TokenApic>(contenido);

                OAuth = oauth.access_token;
                JWT = TokenApic.meta.token;
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,"Error al generar token de APIC", "GetToken", ex);
            }
        }
        public HttpClient GetClient()
        {
            NameValueCollection appSettings = ConfigurationManager.AppSettings;

            _client.DefaultRequestHeaders.Add("x-ibm-client-id", appSettings.Get("x-ibm-client-id"));
            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(appSettings.Get("Accept")));
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", OAuth);
            _client.DefaultRequestHeaders.Add("X-Auth-JWT", JWT);

            return _client;
        }
    }

    public class TokenApic
    {
        public object jsonapi { get; set; }
        public object links { get; set; }
        public Meta meta { get; set; }
    }

    public class Meta
    {
        public string token { get; set; }
    }

    public class OAuth
    {
        public string access_token { get; set; }
    }
}
